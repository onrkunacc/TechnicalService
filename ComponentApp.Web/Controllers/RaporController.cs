using ComponentApp.Common.DTO;
using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.Filters;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO.Compression;
using System.Text;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    [RoleCheck("admin")]   // ── YENİ: Sadece admin erişebilir ─────────────────
    public class RaporController : Controller
    {
        private readonly ComponentAppDbContext _context;
        private readonly IRaporPdfService _raporPdfService;
        private readonly IPdfService _pdfService;

        // Tek seferde ZIP'e alınabilecek en fazla servis sayısı (IIS zaman aşımı / bellek koruması)
        private const int ZipMaksServis = 250;

        public RaporController(ComponentAppDbContext context, IRaporPdfService raporPdfService, IPdfService pdfService)
        {
            _context = context;
            _raporPdfService = raporPdfService;
            _pdfService = pdfService;
        }

        [HttpGet]
        public IActionResult Index([FromQuery] RaporFilterDto f)
        {
            if (!f.Baslangic.HasValue && !f.Bitis.HasValue)
            {
                f.Bitis = DateTime.Today.AddDays(1).AddSeconds(-1);
                f.Baslangic = DateTime.Today.AddDays(-30);
            }

            var vm = BuildViewModel(f);
            return View(vm);
        }

        [HttpGet]
        public IActionResult Pdf([FromQuery] RaporFilterDto f)
        {
            var pdfDto = BuildPdfDto(f);
            var bytes = _raporPdfService.GenerateRaporPdf(pdfDto);
            var fileName = $"ServisRaporu_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
            return File(bytes, "application/pdf", fileName);
        }

        // ── Dropdown: cihazların seri numaralarını JSON olarak döner (filter'da kullanılır) ──
        [HttpGet]
        public JsonResult GetSeriNolar(int? cihazId)
        {
            var q = _context.Cihazlar.AsNoTracking().AsQueryable();
            if (cihazId.HasValue) q = q.Where(x => x.CihazId == cihazId.Value);

            var list = q
                .Where(x => !string.IsNullOrEmpty(x.SeriNo))
                .OrderBy(x => x.SeriNo)
                .Select(x => new { value = x.SeriNo, text = x.SeriNo })
                .Distinct()
                .ToList();

            return Json(list);
        }


        // ── KPI kartına tıklanınca — mevcut filtreye göre servis listesi (offcanvas için) ──
        [HttpGet]
        public IActionResult KpiServisListesi([FromQuery] RaporFilterDto f, string tip)
        {
            var q = BuildServisQuery(f);

            if (tip == "kapanmis") q = q.Where(x => x.KapandiMi);
            else if (tip == "devam") q = q.Where(x => !x.KapandiMi);
            // tip == "toplam" → ekstra filtre yok

            var toplamSayi = q.Count();

            var liste = q
                .OrderByDescending(x => x.KayitTarihi)
                .Take(50)
                .Select(x => new
                {
                    id = x.Id,
                    formNo = x.FormNo ?? "-",
                    kurum = x.Kurum != null ? x.Kurum.HastaneAdi : "-",
                    cihaz = x.Cihaz != null ? x.Cihaz.CihazAdi : (x.CihazAdiArsiv ?? "-"),
                    durum = x.Durum != null ? x.Durum.Ad : "-",
                    kapandiMi = x.KapandiMi,
                    tarih = x.KayitTarihi
                })
                .ToList();

            return Json(new { toplamSayi, liste });
        }

        // ── ZIP: seçili kurumun servis PDF'leri ─────────────────────────────
        // Filtre tarihleri geçerlidir; tumZaman=true ise tarih filtresi yok sayılır.
        private IQueryable<ComponentApp.Data.Models.Servis> BuildZipQuery(RaporFilterDto f, bool tumZaman)
        {
            if (tumZaman)
            {
                f.Baslangic = null;
                f.Bitis = null;
            }
            else if (f.Bitis.HasValue && f.Bitis.Value.TimeOfDay == TimeSpan.Zero)
            {
                // Tarih seçicisi saat göndermez; bitiş gününü de dahil et
                f.Bitis = f.Bitis.Value.Date.AddDays(1).AddSeconds(-1);
            }
            return BuildServisQuery(f);
        }

        [HttpGet]
        public IActionResult ServisPdfZipSayisi([FromQuery] RaporFilterDto f, bool tumZaman = false)
        {
            if (!f.KurumId.HasValue)
                return Json(new { success = false, message = "Önce bir kurum (hastane) seçin." });

            var sayi = BuildZipQuery(f, tumZaman).Count();
            var hastane = _context.Hastaneler.AsNoTracking()
                .Where(h => h.HastaneId == f.KurumId.Value)
                .Select(h => h.HastaneAdi).FirstOrDefault() ?? "Kurum";

            return Json(new { success = true, sayi, hastane, limit = ZipMaksServis, asildi = sayi > ZipMaksServis });
        }

        [HttpGet]
        public IActionResult ServisPdfZip([FromQuery] RaporFilterDto f, bool tumZaman = false)
        {
            if (!f.KurumId.HasValue)
                return BadRequest(new { success = false, message = "Önce bir kurum (hastane) seçin." });

            var hastane = _context.Hastaneler.AsNoTracking()
                .Where(h => h.HastaneId == f.KurumId.Value)
                .Select(h => h.HastaneAdi).FirstOrDefault() ?? "Kurum";

            var baslangic = tumZaman ? null : f.Baslangic;
            var bitisGoster = tumZaman ? null : f.Bitis;

            var servisler = BuildZipQuery(f, tumZaman)
                .OrderBy(x => x.KayitTarihi)
                .Select(x => new { x.Id, x.FormNo })
                .ToList();

            if (servisler.Count == 0)
                return NotFound(new { success = false, message = "Seçilen filtrede servis kaydı bulunamadı." });

            if (servisler.Count > ZipMaksServis)
                return BadRequest(new
                {
                    success = false,
                    message = $"Bir seferde en fazla {ZipMaksServis} servis indirilebilir ({servisler.Count} bulundu). Tarih aralığını daraltın."
                });

            var kullanilanAdlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var hatalar = new List<string>();

            using var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var s in servisler)
                {
                    try
                    {
                        var bytes = _pdfService.GenerateServisRaporu(s.Id);
                        var ad = DosyaAdiTemizle(string.IsNullOrWhiteSpace(s.FormNo) ? $"Servis_{s.Id}" : s.FormNo!);
                        var tamAd = ad + ".pdf";
                        int n = 2;
                        while (!kullanilanAdlar.Add(tamAd)) tamAd = $"{ad}_{n++}.pdf";

                        var entry = zip.CreateEntry(tamAd, CompressionLevel.Fastest);
                        using var es = entry.Open();
                        es.Write(bytes, 0, bytes.Length);
                    }
                    catch (Exception ex)
                    {
                        hatalar.Add($"{s.FormNo ?? s.Id.ToString()}: {ex.Message}");
                    }
                }

                if (hatalar.Count > 0)
                {
                    var entry = zip.CreateEntry("HATALAR.txt");
                    using var w = new StreamWriter(entry.Open(), new UTF8Encoding(true));
                    w.WriteLine("Aşağıdaki servislerin PDF'i oluşturulamadı:");
                    foreach (var h in hatalar) w.WriteLine(h);
                }
            }

            string aralik = tumZaman
                ? "TumZamanlar"
                : $"{(baslangic?.ToString("yyyyMMdd") ?? "baslangic")}-{(bitisGoster?.ToString("yyyyMMdd") ?? "bitis")}";
            var zipAdi = $"{DosyaAdiTemizle(hastane)}_Servisler_{aralik}.zip";

            return File(ms.ToArray(), "application/zip", zipAdi);
        }

        private static string DosyaAdiTemizle(string ad)
        {
            foreach (var ch in Path.GetInvalidFileNameChars()) ad = ad.Replace(ch, '_');
            ad = ad.Trim().Replace(' ', '_');
            return ad.Length > 80 ? ad.Substring(0, 80) : ad;
        }

        // ────────────────────────────────────────────────────────────────────────────────
        private RaporViewModel BuildViewModel(RaporFilterDto f)
        {
            var vm = new RaporViewModel
            {
                Baslangic = f.Baslangic,
                Bitis = f.Bitis,
                KurumId = f.KurumId,
                CihazId = f.CihazId,
                SeriNo = f.SeriNo,
                PersonelId = f.PersonelId,
                CagriNedeniId = f.CagriNedeniId,
                ProblemAciklamaId = f.ProblemAciklamaId,
                DurumId = f.DurumId,

                Hastaneler = _context.Hastaneler.AsNoTracking()
                    .OrderBy(x => x.HastaneAdi)
                    .Select(x => new SelectListItem { Value = x.HastaneId.ToString(), Text = x.HastaneAdi })
                    .ToList(),

                Cihazlar = _context.Cihazlar.AsNoTracking()
                    .OrderBy(x => x.CihazAdi)
                    .Select(x => new SelectListItem { Value = x.CihazId.ToString(), Text = $"{x.CihazAdi} - {x.SeriNo}" })
                    .ToList(),

                SeriNolar = _context.Cihazlar.AsNoTracking()
                    .Where(x => !string.IsNullOrEmpty(x.SeriNo) &&
                                (!f.CihazId.HasValue || x.CihazId == f.CihazId.Value))
                    .OrderBy(x => x.SeriNo)
                    .Select(x => x.SeriNo!)
                    .Distinct()
                    .ToList(),

                Personeller = _context.Kullanicilar.AsNoTracking()
                    .OrderBy(x => x.Isim).ThenBy(x => x.Soyisim)
                    .Select(x => new SelectListItem { Value = x.KullaniciId.ToString(), Text = $"{x.Isim} {x.Soyisim}" })
                    .ToList(),

                CagriNedenleri = _context.CagriNedenleri.AsNoTracking()
                    .OrderBy(x => x.Ad)
                    .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Ad })
                    .ToList(),

                ProblemAciklamalari = _context.ProblemAciklamalari.AsNoTracking()
                    .OrderBy(x => x.Ad)
                    .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Ad })
                    .ToList(),

                Durumlar = _context.Durumlar.AsNoTracking()
                    .OrderBy(x => x.Ad)
                    .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Ad })
                    .ToList()
            };

            var q = BuildServisQuery(f);

            vm.ToplamServis = q.Count();
            vm.DevamEden = q.Count(x => !x.KapandiMi);
            vm.Kapanmis = q.Count(x => x.KapandiMi);

            var personelTop = q
                .GroupBy(x => x.KaydiYapan != null ? (x.KaydiYapan.Isim + " " + x.KaydiYapan.Soyisim) : "Bilinmiyor")
                .Select(g => new { Ad = g.Key, Say = g.Count() })
                .OrderByDescending(x => x.Say).Take(10).ToList();
            vm.PersonelLabels = personelTop.Select(x => x.Ad).ToList();
            vm.PersonelValues = personelTop.Select(x => x.Say).ToList();

            var cihazTop = q
                .GroupBy(x => x.Cihaz != null
                    ? (x.Cihaz.CihazAdi ?? "Cihaz") + " · " + (x.Cihaz.SeriNo ?? "-")
                    : (x.CihazAdiArsiv != null ? x.CihazAdiArsiv + " · " + (x.CihazSeriNoArsiv ?? "-") : "Cihaz"))
                .Select(g => new { Ad = g.Key, Say = g.Count() })
                .OrderByDescending(x => x.Say).Take(10).ToList();
            vm.CihazLabels = cihazTop.Select(x => x.Ad).ToList();
            vm.CihazValues = cihazTop.Select(x => x.Say).ToList();

            var hastaneTop = q
                .GroupBy(x => x.Kurum != null ? (x.Kurum.HastaneAdi ?? "Kurum") : "Kurum")
                .Select(g => new { Ad = g.Key, Say = g.Count() })
                .OrderByDescending(x => x.Say).Take(10).ToList();
            vm.HastaneLabels = hastaneTop.Select(x => x.Ad).ToList();
            vm.HastaneValues = hastaneTop.Select(x => x.Say).ToList();

            var problemTop = q
                .GroupBy(x => x.ProblemAciklama != null ? (x.ProblemAciklama.Ad ?? "Problem") : "Problem")
                .Select(g => new { Ad = g.Key, Say = g.Count() })
                .OrderByDescending(x => x.Say).Take(10).ToList();
            vm.ProblemLabels = problemTop.Select(x => x.Ad).ToList();
            vm.ProblemValues = problemTop.Select(x => x.Say).ToList();

            vm.Rows = q
                .OrderByDescending(x => x.KayitTarihi).Take(200)
                .Select(x => new RaporRowVm
                {
                    Id = x.Id,
                    FormNo = x.FormNo ?? "-",
                    Kurum = x.Kurum != null ? (x.Kurum.HastaneAdi ?? "-") : "-",
                    Cihaz = x.Cihaz != null ? (x.Cihaz.CihazAdi ?? "-") : (x.CihazAdiArsiv ?? "-"),
                    SeriNo = x.Cihaz != null ? (x.Cihaz.SeriNo ?? "-") : (x.CihazSeriNoArsiv ?? "-"),
                    Durum = x.Durum != null ? (x.Durum.Ad ?? "-") : "-",
                    CagriNedeni = x.CagriNedeni != null ? (x.CagriNedeni.Ad ?? "-") : "-",
                    Problem = x.ProblemAciklama != null ? (x.ProblemAciklama.Ad ?? "-") : "-",
                    Personel = x.KaydiYapan != null ? $"{x.KaydiYapan.Isim} {x.KaydiYapan.Soyisim}" : "-",
                    KayitTarihi = x.KayitTarihi
                })
                .ToList();

            return vm;
        }

        private RaporPdfDto BuildPdfDto(RaporFilterDto f)
        {
            var q = BuildServisQuery(f);

            var dto = new RaporPdfDto
            {
                Baslik = "Servis Raporu",
                UretimTarihi = DateTime.Now,
                Filter = f,
                ToplamServis = q.Count(),
                DevamEden = q.Count(x => !x.KapandiMi),
                Kapanmis = q.Count(x => x.KapandiMi),
            };

            dto.PersonelKarsilastirma = q
                .GroupBy(x => x.KaydiYapan != null ? (x.KaydiYapan.Isim + " " + x.KaydiYapan.Soyisim) : "Bilinmiyor")
                .Select(g => new KeyValueItem { Ad = g.Key, Sayı = g.Count() })
                .OrderByDescending(x => x.Sayı).Take(10).ToList();

            dto.CihazKarsilastirma = q
                .GroupBy(x => x.Cihaz != null
                    ? (x.Cihaz.CihazAdi ?? "Cihaz") + " · " + (x.Cihaz.SeriNo ?? "-")
                    : (x.CihazAdiArsiv != null ? x.CihazAdiArsiv + " · " + (x.CihazSeriNoArsiv ?? "-") : "Cihaz"))
                .Select(g => new KeyValueItem { Ad = g.Key, Sayı = g.Count() })
                .OrderByDescending(x => x.Sayı).Take(10).ToList();

            dto.HastaneKarsilastirma = q
                .GroupBy(x => x.Kurum != null ? (x.Kurum.HastaneAdi ?? "Kurum") : "Kurum")
                .Select(g => new KeyValueItem { Ad = g.Key, Sayı = g.Count() })
                .OrderByDescending(x => x.Sayı).Take(10).ToList();

            dto.ProblemKarsilastirma = q
                .GroupBy(x => x.ProblemAciklama != null ? (x.ProblemAciklama.Ad ?? "Problem") : "Problem")
                .Select(g => new KeyValueItem { Ad = g.Key, Sayı = g.Count() })
                .OrderByDescending(x => x.Sayı).Take(10).ToList();

            dto.Detaylar = q
                .OrderByDescending(x => x.KayitTarihi).Take(40)
                .Select(x => new RaporServisRow
                {
                    FormNo = x.FormNo ?? "-",
                    Kurum = x.Kurum != null ? (x.Kurum.HastaneAdi ?? "-") : "-",
                    Cihaz = x.Cihaz != null ? (x.Cihaz.CihazAdi ?? "-") : (x.CihazAdiArsiv ?? "-"),
                    SeriNo = x.Cihaz != null ? (x.Cihaz.SeriNo ?? "-") : (x.CihazSeriNoArsiv ?? "-"),
                    Durum = x.Durum != null ? (x.Durum.Ad ?? "-") : "-",
                    CagriNedeni = x.CagriNedeni != null ? (x.CagriNedeni.Ad ?? "-") : "-",
                    Problem = x.ProblemAciklama != null ? (x.ProblemAciklama.Ad ?? "-") : "-",
                    Personel = x.KaydiYapan != null ? $"{x.KaydiYapan.Isim} {x.KaydiYapan.Soyisim}" : "-",
                    KayitTarihi = x.KayitTarihi
                })
                .ToList();

            return dto;
        }

        private IQueryable<ComponentApp.Data.Models.Servis> BuildServisQuery(RaporFilterDto f)
        {
            IQueryable<ComponentApp.Data.Models.Servis> q = _context.Servisler
                .AsNoTracking()
                .Include(s => s.Kurum)
                .Include(s => s.Cihaz)
                .Include(s => s.Durum)
                .Include(s => s.CagriNedeni)
                .Include(s => s.ProblemAciklama)
                .Include(s => s.KaydiYapan)
                .Include(s => s.Kapatan);

            if (f.Baslangic.HasValue) q = q.Where(x => x.KayitTarihi >= f.Baslangic.Value);
            if (f.Bitis.HasValue) q = q.Where(x => x.KayitTarihi <= f.Bitis.Value);
            if (f.KurumId.HasValue) q = q.Where(x => x.KurumId == f.KurumId.Value);
            if (f.CihazId.HasValue) q = q.Where(x => x.CihazId == f.CihazId.Value);
            if (!string.IsNullOrWhiteSpace(f.SeriNo))
                q = q.Where(x => (x.Cihaz != null && x.Cihaz.SeriNo == f.SeriNo) || x.CihazSeriNoArsiv == f.SeriNo);
            if (f.PersonelId.HasValue) q = q.Where(x => x.KaydiYapanId == f.PersonelId.Value);
            if (f.CagriNedeniId.HasValue) q = q.Where(x => x.CagriNedeniId == f.CagriNedeniId.Value);
            if (f.ProblemAciklamaId.HasValue) q = q.Where(x => x.ProblemAciklamaId == f.ProblemAciklamaId.Value);
            if (f.DurumId.HasValue) q = q.Where(x => x.DurumId == f.DurumId.Value);

            return q;
        }


        [HttpGet]
        public IActionResult ParcaRapor([FromQuery] ParcaRaporFilterDto f)
        {
            if (!f.Baslangic.HasValue && !f.Bitis.HasValue)
            {
                f.Bitis = DateTime.Today.AddDays(1).AddSeconds(-1);
                f.Baslangic = DateTime.Today.AddDays(-30);
            }

            var vm = BuildParcaRaporViewModel(f);
            return View(vm);
        }

        private ParcaRaporViewModel BuildParcaRaporViewModel(ParcaRaporFilterDto f)
        {
            var vm = new ParcaRaporViewModel
            {
                Baslangic = f.Baslangic,
                Bitis = f.Bitis,
                KullaniciId = f.KullaniciId,
                ParcaId = f.ParcaId,
                HastaneId = f.HastaneId,

                Kullanicilar = _context.Kullanicilar.AsNoTracking()
                    .OrderBy(k => k.Isim).ThenBy(k => k.Soyisim)
                    .Select(k => new SelectListItem { Value = k.KullaniciId.ToString(), Text = $"{k.Isim} {k.Soyisim}" })
                    .ToList(),

                Parcalar = _context.Parcalar.AsNoTracking()
                    .OrderBy(p => p.ParcaTanimi)
                    .Select(p => new SelectListItem { Value = p.ParcaId.ToString(), Text = $"{p.ParcaTanimi} ({p.ParcaNo})" })
                    .ToList(),

                Hastaneler = _context.Hastaneler.AsNoTracking()
                    .OrderBy(h => h.HastaneAdi)
                    .Select(h => new SelectListItem { Value = h.HastaneId.ToString(), Text = h.HastaneAdi })
                    .ToList()
            };

            var q = _context.ParcaHareketleri
                .AsNoTracking()
                .Include(x => x.Parca)
                .Include(x => x.Kullanici)
                .Include(x => x.Servis).ThenInclude(s => s.Kurum)
                .AsQueryable();

            if (f.Baslangic.HasValue) q = q.Where(x => x.Tarih >= f.Baslangic.Value);
            if (f.Bitis.HasValue) q = q.Where(x => x.Tarih <= f.Bitis.Value);
            if (f.KullaniciId.HasValue) q = q.Where(x => x.KullaniciId == f.KullaniciId.Value);
            if (f.ParcaId.HasValue) q = q.Where(x => x.ParcaId == f.ParcaId.Value);
            if (f.HastaneId.HasValue) q = q.Where(x => x.Servis != null && x.Servis.KurumId == f.HastaneId.Value);

            var list = q.ToList();

            vm.ToplamHareketSayisi = list.Count;
            vm.ToplamKullanimAdedi = list.Sum(x => x.Adet);
            vm.FarkliParcaSayisi = list.Select(x => x.ParcaId).Distinct().Count();
            vm.FarkliKullaniciSayisi = list.Select(x => x.KullaniciId).Distinct().Count();

            // ── Kullanıcı bazlı ──────────────────────────────────────────────────
            vm.KullaniciBazli = list
                .GroupBy(x => x.Kullanici != null ? $"{x.Kullanici.Isim} {x.Kullanici.Soyisim}" : "Bilinmiyor")
                .Select(g => new KullaniciParcaOzet
                {
                    Ad = g.Key,
                    ToplamAdet = g.Sum(x => x.Adet),
                    ServisSayisi = g.Select(x => x.ServisId).Distinct().Count(),
                    FarkliParcaSayisi = g.Select(x => x.ParcaId).Distinct().Count()
                })
                .OrderByDescending(x => x.ToplamAdet)
                .ToList();

            // ── Parça bazlı ──────────────────────────────────────────────────────
            var stokListesi = _context.Set<Stok_Parcalar>().AsNoTracking().ToList();

            vm.ParcaBazli = list
                .GroupBy(x => new { x.ParcaId, Adi = x.Parca?.ParcaTanimi ?? "-", No = x.Parca?.ParcaNo ?? "-" })
                .Select(g =>
                {
                    var stok = stokListesi.FirstOrDefault(s =>
                        s.ParcaAdi.Trim().ToLower() == g.Key.Adi.Trim().ToLower() &&
                        s.ParcaSeriNo.Trim().ToLower() == g.Key.No.Trim().ToLower());
                    return new ParcaKullanimOzet
                    {
                        ParcaAdi = g.Key.Adi,
                        ParcaNo = g.Key.No,
                        ToplamKullanilan = g.Sum(x => x.Adet),
                        KullanimSayisi = g.Count(),
                        MevcutStok = stok?.Adet ?? 0
                    };
                })
                .OrderByDescending(x => x.ToplamKullanilan)
                .ToList();

            // ── Hastane bazlı ────────────────────────────────────────────────────
            vm.HastaneBazli = list
                .Where(x => x.Servis?.Kurum != null)
                .GroupBy(x => x.Servis!.Kurum!.HastaneAdi)
                .Select(g => new HastaneParcaOzet
                {
                    HastaneAdi = g.Key,
                    ToplamAdet = g.Sum(x => x.Adet),
                    FarkliParcaSayisi = g.Select(x => x.ParcaId).Distinct().Count()
                })
                .OrderByDescending(x => x.ToplamAdet)
                .ToList();

            // ── Detay liste ──────────────────────────────────────────────────────
            vm.Detaylar = list
                .OrderByDescending(x => x.Tarih)
                .Take(200)
                .Select(x => new ParcaHareketDetayRow
                {
                    Kullanici = x.Kullanici != null ? $"{x.Kullanici.Isim} {x.Kullanici.Soyisim}" : "-",
                    ParcaAdi = x.Parca?.ParcaTanimi ?? "-",
                    ParcaNo = x.Parca?.ParcaNo ?? "-",
                    Adet = x.Adet,
                    Hastane = x.Servis?.Kurum?.HastaneAdi ?? "-",
                    ServisFormNo = x.Servis?.FormNo ?? "-",
                    ServisId = x.ServisId,
                    Tarih = x.Tarih
                })
                .ToList();

            // ── Güncel stok durumu ───────────────────────────────────────────────
            var son30Gun = DateTime.Now.AddDays(-30);
            var son30GunKullanimlari = _context.ParcaHareketleri
                .AsNoTracking()
                .Include(x => x.Parca)
                .Where(x => x.Tarih >= son30Gun)
                .ToList();

            vm.StokDurumu = stokListesi
                .Select(s =>
                {
                    var kullanim = son30GunKullanimlari
                        .Where(x =>
                            (x.Parca?.ParcaTanimi ?? "").Trim().ToLower() == s.ParcaAdi.Trim().ToLower() &&
                            (x.Parca?.ParcaNo ?? "").Trim().ToLower() == s.ParcaSeriNo.Trim().ToLower())
                        .Sum(x => x.Adet);

                    return new StokDurumRow
                    {
                        ParcaAdi = s.ParcaAdi,
                        ParcaNo = s.ParcaSeriNo,
                        MevcutStok = s.Adet,
                        StokDurumu = s.StokDurumu,
                        Son30GunKullanim = kullanim
                    };
                })
                .OrderBy(s => s.MevcutStok)
                .ToList();

            return vm;
        }
    }
}