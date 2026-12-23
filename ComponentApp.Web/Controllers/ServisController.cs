using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class ServisController : Controller
    {
        private readonly IServisService _servisService;
        private readonly IHastaneService _hastaneService;
        private readonly ICihazService _cihazService;
        private readonly ICagriNedeniService _cagriNedeniService;
        private readonly IProblemAciklamaService _problemAciklamaService;
        private readonly IDurumService _durumService;
        private readonly IKullaniciService _kullaniciService;
        private readonly IParcaService _parcaService;
        private readonly IYedekParcaService _yedekParcaService;
        private readonly ILogger<ServisController> _logger;
        private readonly IPdfService _pdfService;
        private readonly ComponentAppDbContext _context;   // ← YENİ: server-side DataTable için

        public ServisController(
            IServisService servisService,
            IHastaneService hastaneService,
            ICihazService cihazService,
            ICagriNedeniService cagriNedeniService,
            IProblemAciklamaService problemAciklamaService,
            IDurumService durumService,
            IKullaniciService kullaniciService,
            IParcaService parcaService,
            IYedekParcaService yedekParcaService,
            ILogger<ServisController> logger,
            IPdfService pdfService,
            ComponentAppDbContext context)               // ← YENİ
        {
            _servisService = servisService;
            _hastaneService = hastaneService;
            _cihazService = cihazService;
            _cagriNedeniService = cagriNedeniService;
            _problemAciklamaService = problemAciklamaService;
            _durumService = durumService;
            _kullaniciService = kullaniciService;
            _parcaService = parcaService;
            _yedekParcaService = yedekParcaService;
            _logger = logger;
            _pdfService = pdfService;
            _context = context;                            // ← YENİ
        }

        // ── Yardımcı: session'dan admin mi kontrol et ─────────────────────
        private bool IsAdmin() =>
            string.Equals(HttpContext.Session.GetString("Rol"), "admin",
                StringComparison.OrdinalIgnoreCase);

        private int GetSessionUserId()
        {
            var id = HttpContext.Session.GetInt32("KullaniciId") ?? 0;
            if (id > 0) return id;
            var str = HttpContext.Session.GetString("UserId");
            return int.TryParse(str, out var parsed) ? parsed : 0;
        }

        // ── Index ─────────────────────────────────────────────────────────

        public IActionResult Index()
        {
            try
            {
                ViewBag.SessionUserId = GetSessionUserId();
                ViewBag.IsAdmin = IsAdmin();

                var viewModel = new ServisListViewModel
                {
                    // Boş bırakıyoruz; DataTable'lar server-side AJAX ile dolacak.
                    DevamEdenServisler = new List<Servis>(),
                    KapanmisServisler = new List<Servis>()
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Servis listesi yüklenirken hata oluştu.");
                TempData["Error"] = "Servis listesi yüklenirken bir hata oluştu.";
                return RedirectToAction("Error", "Home");
            }
        }

        // ── YENİ: Server-side DataTable — Devam Eden Servisler ────────────
        [HttpGet]
        public async Task<IActionResult> GetActiveServisData(
            int draw, int start, int length, string? searchValue, CancellationToken ct)
        {
            try
            {
                var q = _context.Servisler
                    .AsNoTracking()
                    .Where(s => s.KapanmaTarih == null)
                    .Include(s => s.Kurum)
                    .Include(s => s.Cihaz)
                    .Include(s => s.Durum)
                    .Include(s => s.CagriNedeni)
                    .Include(s => s.ProblemAciklama)
                    .Include(s => s.Personel)
                    .Include(s => s.KaydiYapan)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchValue))
                {
                    var s = searchValue.Trim();
                    q = q.Where(x =>
                        (x.FormNo != null && x.FormNo.Contains(s)) ||
                        (x.Kurum != null && x.Kurum.HastaneAdi.Contains(s)) ||
                        ((x.Cihaz != null && x.Cihaz.CihazAdi.Contains(s)) || (x.CihazAdiArsiv != null && x.CihazAdiArsiv.Contains(s))) ||
                        ((x.Cihaz != null && x.Cihaz.SeriNo.Contains(s)) || (x.CihazSeriNoArsiv != null && x.CihazSeriNoArsiv.Contains(s))) ||
                        (x.Durum != null && x.Durum.Ad.Contains(s)) ||
                        (x.CagriNedeni != null && x.CagriNedeni.Ad.Contains(s)) ||
                        (x.ProblemAciklama != null && x.ProblemAciklama.Ad.Contains(s)) ||
                        (x.Personel != null && (x.Personel.Isim + " " + x.Personel.Soyisim).Contains(s)) ||
                        (x.KaydiYapan != null && (x.KaydiYapan.Isim + " " + x.KaydiYapan.Soyisim).Contains(s)) ||
                        (x.Detay != null && x.Detay.Contains(s)) ||
                        (x.Aciklama != null && x.Aciklama.Contains(s)) ||
                        (x.YapilanIsler != null && x.YapilanIsler.Contains(s)));
                }

                var total = await q.CountAsync(ct);
                var sessionUserId = GetSessionUserId();
                var isAdmin = IsAdmin();

                var rows = await q
                    .OrderByDescending(s => s.KayitTarihi)
                    .Skip(start).Take(length)
                    .Select(s => new
                    {
                        id = s.Id,
                        formNo = s.FormNo,
                        kurumAdi = s.Kurum != null ? s.Kurum.HastaneAdi : "-",
                        cihazAdi = s.Cihaz != null ? s.Cihaz.CihazAdi : (s.CihazAdiArsiv ?? "-"),
                        seriNo = s.Cihaz != null ? s.Cihaz.SeriNo : (s.CihazSeriNoArsiv ?? "-"),
                        durumAdi = s.Durum != null ? s.Durum.Ad : "-",
                        cagriNedeni = s.CagriNedeni != null ? s.CagriNedeni.Ad : "-",
                        problem = s.ProblemAciklama != null ? s.ProblemAciklama.Ad : "-",
                        personel = s.Personel != null ? (s.Personel.Isim + " " + s.Personel.Soyisim) : "-",
                        kayitTarihi = s.KayitTarihi.HasValue ? s.KayitTarihi.Value.ToString("dd.MM.yyyy") : "-",
                        acan = s.KaydiYapan != null ? (s.KaydiYapan.Isim + " " + s.KaydiYapan.Soyisim) : "-",
                        kaydiYapanId = s.KaydiYapanId,
                        canEdit = isAdmin || s.KaydiYapanId == sessionUserId
                    })
                    .ToListAsync(ct);

                return Json(new { draw, recordsTotal = total, recordsFiltered = total, data = rows });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetActiveServisData hata");
                return StatusCode(500);
            }
        }

        // ── YENİ: Server-side DataTable — Kapanmış Servisler ──────────────
        [HttpGet]
        public async Task<IActionResult> GetClosedServisData(
            int draw, int start, int length, string? searchValue, CancellationToken ct)
        {
            try
            {
                var q = _context.Servisler
                    .AsNoTracking()
                    .Where(s => s.KapanmaTarih != null)
                    .Include(s => s.Kurum)
                    .Include(s => s.Cihaz)
                    .Include(s => s.CagriNedeni)
                    .Include(s => s.ProblemAciklama)
                    .Include(s => s.KaydiYapan)
                    .Include(s => s.Kapatan)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchValue))
                {
                    var s = searchValue.Trim();
                    q = q.Where(x =>
                        (x.FormNo != null && x.FormNo.Contains(s)) ||
                        (x.Kurum != null && x.Kurum.HastaneAdi.Contains(s)) ||
                        ((x.Cihaz != null && x.Cihaz.CihazAdi.Contains(s)) || (x.CihazAdiArsiv != null && x.CihazAdiArsiv.Contains(s))) ||
                        ((x.Cihaz != null && x.Cihaz.SeriNo.Contains(s)) || (x.CihazSeriNoArsiv != null && x.CihazSeriNoArsiv.Contains(s))) ||
                        (x.CagriNedeni != null && x.CagriNedeni.Ad.Contains(s)) ||
                        (x.ProblemAciklama != null && x.ProblemAciklama.Ad.Contains(s)) ||
                        (x.KaydiYapan != null && (x.KaydiYapan.Isim + " " + x.KaydiYapan.Soyisim).Contains(s)) ||
                        (x.Kapatan != null && (x.Kapatan.Isim + " " + x.Kapatan.Soyisim).Contains(s)) ||
                        (x.Detay != null && x.Detay.Contains(s)) ||
                        (x.Aciklama != null && x.Aciklama.Contains(s)) ||
                        (x.YapilanIsler != null && x.YapilanIsler.Contains(s)));
                }

                var total = await q.CountAsync(ct);
                var sessionUserId = GetSessionUserId();
                var isAdmin = IsAdmin();

                var rows = await q
                    .OrderByDescending(s => s.KapanmaTarih)
                    .Skip(start).Take(length)
                    .Select(s => new
                    {
                        id = s.Id,
                        formNo = s.FormNo,
                        kurumAdi = s.Kurum != null ? s.Kurum.HastaneAdi : "-",
                        cihazAdi = s.Cihaz != null ? s.Cihaz.CihazAdi : (s.CihazAdiArsiv ?? "-"),
                        seriNo = s.Cihaz != null ? s.Cihaz.SeriNo : (s.CihazSeriNoArsiv ?? "-"),
                        kapanmaTarihi = s.KapanmaTarih.HasValue ? s.KapanmaTarih.Value.ToString("dd.MM.yyyy") : "-",
                        kapanmaTarihiSort = s.KapanmaTarih.HasValue ? s.KapanmaTarih.Value.ToString("yyyy-MM-ddTHH:mm:ss") : "",
                        cagriNedeni = s.CagriNedeni != null ? s.CagriNedeni.Ad : "-",
                        problem = s.ProblemAciklama != null ? s.ProblemAciklama.Ad : "-",
                        acan = s.KaydiYapan != null ? (s.KaydiYapan.Isim + " " + s.KaydiYapan.Soyisim) : "-",
                        kapatan = s.Kapatan != null ? (s.Kapatan.Isim + " " + s.Kapatan.Soyisim) : "-",
                        cozumTarihi = s.CozumTarihi.HasValue ? s.CozumTarihi.Value.ToString("dd.MM.yyyy") : "-",
                        kaydiYapanId = s.KaydiYapanId,
                        canEdit = isAdmin || s.KaydiYapanId == sessionUserId
                    })
                    .ToListAsync(ct);

                return Json(new { draw, recordsTotal = total, recordsFiltered = total, data = rows });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetClosedServisData hata");
                return StatusCode(500);
            }
        }

        // ── Create ────────────────────────────────────────────────────────
        public IActionResult Create()
        {
            try
            {
                var vm = new ServisViewModel
                {
                    // ── Kurum alfabetik sıralı (zaten mevcuttu, korunuyor) ──
                    Hastaneler = _hastaneService.GetAllHastaneler().OrderBy(h => h.HastaneAdi).ToList(),
                    Cihazlar = Enumerable.Empty<SelectListItem>(),
                    CagriNedenleri = _cagriNedeniService.GetAll(),
                    ProblemAciklamalari = _problemAciklamaService.GetAll(),
                    Durumlar = _durumService.GetAll(),
                    Personeller = _kullaniciService.GetAktifKullanicilar(),
                    Parcalar = Enumerable.Empty<Parca>()
                };
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yeni servis formu hazırlanırken hata oluştu.");
                TempData["Error"] = "Form yüklenemedi.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServisViewModel model, bool closeAfterSave = false)
        {
            if (!ModelState.IsValid)
            {
                model.Hastaneler = _hastaneService.GetAllHastaneler().OrderBy(h => h.HastaneAdi).ToList();
                model.CagriNedenleri = _cagriNedeniService.GetAll();
                model.ProblemAciklamalari = _problemAciklamaService.GetAll();
                model.Durumlar = _durumService.GetAll();
                model.Personeller = _kullaniciService.GetAktifKullanicilar();
                var cq = _cihazService.GetAllCihazlar().AsQueryable();
                if (model.KurumId > 0) cq = cq.Where(c => c.HastaneId == model.KurumId);
                model.Cihazlar = cq.Select(c => new SelectListItem { Value = c.CihazId.ToString(), Text = $"{c.CihazAdi} - {c.SeriNo}" }).ToList();
                model.Parcalar = _parcaService.GetAllParcalar().Where(p => p.HastaneId == null || p.HastaneId == model.KurumId).ToList();
                TempData["Error"] = "Lütfen tüm zorunlu alanları doldurun.";
                return View(model);
            }

            try
            {
                var sessionUserId = GetSessionUserId();
                if (sessionUserId <= 0)
                {
                    TempData["Error"] = "Oturum bilgisi bulunamadı.";
                    return RedirectToAction("Login", "Auth");
                }

                var servis = new Servis
                {
                    KurumId = model.KurumId,
                    CihazId = model.CihazId,
                    CagriNedeniId = model.CagriNedeniId,
                    ProblemAciklamaId = model.ProblemAciklamaId,
                    DurumId = model.DurumId,
                    PersonelId = model.PersonelId,
                    KaydiYapanId = sessionUserId,
                    Detay = model.Detay,
                    YapilanIsler = model.YapilanIsler,
                    Aciklama = model.Aciklama,
                    LabPersonelAdi = model.LabPersonelAdi,
                    CagriAlinmaTarih = model.CagriAlinmaTarih ?? DateTime.Now,
                    CalismaBaslangic = model.CalismaBaslangic,
                    CozumTarihi = model.CozumTarihi,
                    SeyahatDakika = model.SeyahatDakika,
                    CalismaDakika = model.CalismaDakika
                };

                _servisService.Add(servis);

                var yedekParcaInputs = new List<YedekParcaInput>();
                if (!string.IsNullOrWhiteSpace(model.YedekParcalarJson))
                {
                    try
                    {
                        yedekParcaInputs = JsonSerializer.Deserialize<List<YedekParcaInput>>(
                            model.YedekParcalarJson!,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                            ?? new List<YedekParcaInput>();
                    }
                    catch (Exception jex)
                    {
                        _logger.LogWarning(jex, "YedekParcalarJson deserialize edilemedi.");
                    }
                }

                var gecerliParcalar = yedekParcaInputs
                    .Where(i => i != null && i.ParcaId > 0 && i.Adet > 0)
                    .ToList();

                if (gecerliParcalar.Any())
                {
                    var yetersizler = new List<string>();
                    foreach (var item in gecerliParcalar)
                    {
                        if (!_parcaService.StokYeterliMi(item.ParcaId, item.Adet))
                        {
                            var mevcut = _parcaService.GetStokAdedi(item.ParcaId);
                            yetersizler.Add($"{item.ParcaAd ?? "Parça"} (Mevcut: {mevcut}, İstenen: {item.Adet})");
                        }
                    }

                    if (yetersizler.Any())
                    {
                        _servisService.Delete(servis.Id);
                        TempData["Error"] = "Stokta yeterli parça yok: " + string.Join(", ", yetersizler);
                        model.Hastaneler = _hastaneService.GetAllHastaneler().OrderBy(h => h.HastaneAdi).ToList();
                        model.CagriNedenleri = _cagriNedeniService.GetAll();
                        model.ProblemAciklamalari = _problemAciklamaService.GetAll();
                        model.Durumlar = _durumService.GetAll();
                        model.Personeller = _kullaniciService.GetAktifKullanicilar();
                        model.Parcalar = _parcaService.GetAllParcalar().ToList();
                        var cq2 = _cihazService.GetAllCihazlar().AsQueryable();
                        if (model.KurumId > 0) cq2 = cq2.Where(c => c.HastaneId == model.KurumId);
                        model.Cihazlar = cq2.Select(c => new SelectListItem { Value = c.CihazId.ToString(), Text = $"{c.CihazAdi} - {c.SeriNo}" }).ToList();
                        return View(model);
                    }

                    var kayitlar = gecerliParcalar
                        .Select(i => new YedekParca { ParcaId = i.ParcaId, ParcaNo = i.ParcaNo ?? "", Ad = i.ParcaAd ?? "", Adet = i.Adet, ServisId = servis.Id })
                        .ToList();

                    await _yedekParcaService.AddRangeAsync(kayitlar);

                    // ── Her parça için: stoktan düş + ParcaHareket denetim kaydı oluştur ──
                    foreach (var item in gecerliParcalar)
                    {
                        _parcaService.StoktanDus(item.ParcaId, item.Adet);

                        _context.ParcaHareketleri.Add(new ParcaHareket
                        {
                            ParcaId = item.ParcaId,
                            Adet = item.Adet,
                            ServisId = servis.Id,
                            KullaniciId = sessionUserId,
                            Tarih = DateTime.Now
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                if (closeAfterSave)
                    _servisService.CloseServis(servis.Id, sessionUserId, DateTime.Now);

                TempData["Success"] = closeAfterSave ? "Servis kaydedildi ve kapatıldı." : "Yeni servis başarıyla kaydedildi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Servis kaydı sırasında hata oluştu.");
                TempData["Error"] = "Servis kaydedilemedi.";
                model.Hastaneler = _hastaneService.GetAllHastaneler().OrderBy(h => h.HastaneAdi).ToList();
                model.CagriNedenleri = _cagriNedeniService.GetAll();
                model.ProblemAciklamalari = _problemAciklamaService.GetAll();
                model.Durumlar = _durumService.GetAll();
                model.Personeller = _kullaniciService.GetAktifKullanicilar();
                model.Parcalar = _parcaService.GetAllParcalar().ToList();
                var cq = _cihazService.GetAllCihazlar().AsQueryable();
                if (model.KurumId > 0) cq = cq.Where(c => c.HastaneId == model.KurumId);
                model.Cihazlar = cq.Select(c => new SelectListItem { Value = c.CihazId.ToString(), Text = $"{c.CihazAdi} - {c.SeriNo}" }).ToList();
                return View(model);
            }
        }

        [HttpGet, ResponseCache(Duration = 30, Location = ResponseCacheLocation.Client)]
        public IActionResult GetParcalarByHastane([FromQuery] int hastaneId)
        {
            try
            {
                var parcalarRaw = _parcaService.GetAllParcalar()
                    .Where(p => hastaneId <= 0 || p.HastaneId == null || p.HastaneId == hastaneId)
                    .ToList();

                // ── YENİ: Stok listesini tek seferde çek, N+1 sorgudan kaçın ──────
                var stokListesi = _parcaService.GetStokParcalar();

                var parcalar = parcalarRaw.Select(p =>
                {
                    var stok = stokListesi.FirstOrDefault(s =>
                        s.ParcaAdi.Trim().ToLower() == (p.ParcaTanimi ?? "").Trim().ToLower() &&
                        s.ParcaSeriNo.Trim().ToLower() == (p.ParcaNo ?? "").Trim().ToLower());

                    return new
                    {
                        value = p.ParcaId,
                        text = $"{p.ParcaTanimi} ({p.ParcaNo})",
                        no = p.ParcaNo,
                        ad = p.ParcaTanimi,
                        stok = stok?.Adet ?? 0          // ← YENİ
                    };
                }).ToList();

                return Ok(parcalar);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Parça listesi alınamadı!");
                return StatusCode(500, new { success = false, message = "Parça listesi alınamadı." });
            }
        }

        // ── GetCihazlarByHastane ──────────────────────────────────────────
        // GÜNCELLEME: Artık sadece "Pasif" olmayan cihazlar dropdown'a düşer.
        [HttpGet, ResponseCache(Duration = 30, Location = ResponseCacheLocation.Client)]
        public IActionResult GetCihazlarByHastane([FromQuery] int hastaneId)
        {
            if (hastaneId <= 0) return Ok(Array.Empty<object>());
            try
            {
                var cihazlar = _cihazService.GetAllCihazlar()
                    .Where(c => c.HastaneId == hastaneId)
                    // ── YENİ: Pasif cihazlar servis formunda görünmesin ──
                    .Where(c => !(c.Durum ?? "").ToLower().Contains("pasif"))
                    .OrderBy(c => c.CihazAdi)
                    .Select(c => new { value = c.CihazId, text = $"{c.CihazAdi} - {c.SeriNo}" })
                    .ToList();
                return Ok(cihazlar);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz listesi alınamadı!");
                return StatusCode(500, new { success = false, message = "Cihaz listesi alınamadı." });
            }
        }

        // ── Details ───────────────────────────────────────────────────────

        public IActionResult Details(int id)
        {
            try
            {
                var servis = _servisService.GetById(id);
                if (servis == null) { TempData["Error"] = "Servis bulunamadı."; return RedirectToAction("Index"); }

                var vm = new ServisViewModel
                {
                    Id = servis.Id,
                    FormNo = servis.FormNo,
                    KayitTarihi = servis.KayitTarihi,
                    KurumId = servis.KurumId,
                    CihazId = servis.CihazId,
                    DurumId = servis.DurumId,
                    KurumAdi = servis.Kurum?.HastaneAdi,
                    CihazAdi = servis.Cihaz?.CihazAdi ?? servis.CihazAdiArsiv,
                    CihazSeriNo = servis.Cihaz?.SeriNo ?? servis.CihazSeriNoArsiv,
                    DurumAdi = servis.Durum?.Ad,
                    Detay = servis.Detay,
                    Aciklama = servis.Aciklama,
                    YapilanIsler = servis.YapilanIsler,
                    DigerPersoneller = servis.DigerPersoneller,
                    LabPersonelAdi = servis.LabPersonelAdi,

                    // ── YENİ: Sorumlular ─────────────────────────────────────────
                    KaydiYapanId = servis.KaydiYapanId,
                    KaydiYapanAdi = servis.KaydiYapan != null ? $"{servis.KaydiYapan.Isim} {servis.KaydiYapan.Soyisim}" : null,
                    KapatanAdi = servis.Kapatan != null ? $"{servis.Kapatan.Isim} {servis.Kapatan.Soyisim}" : null,
                    PersonelId = servis.PersonelId,
                    PersonelAdi = servis.Personel != null ? $"{servis.Personel.Isim} {servis.Personel.Soyisim}" : null,

                    // ── YENİ: Çağrı / Problem ─────────────────────────────────────
                    CagriNedeniId = servis.CagriNedeniId,
                    CagriNedeniAdi = servis.CagriNedeni?.Ad,
                    ProblemAciklamaId = servis.ProblemAciklamaId,
                    ProblemAciklamaAdi = servis.ProblemAciklama?.Ad,

                    // ── YENİ: Tarihler ─────────────────────────────────────────────
                    CagriAlinmaTarih = servis.CagriAlinmaTarih,
                    AcmaTarihi = servis.AcmaTarihi,
                    CalismaBaslangic = servis.CalismaBaslangic,
                    CozumTarihi = servis.CozumTarihi,
                    KapanmaTarih = servis.KapanmaTarih,
                    KapandiMi = servis.KapandiMi,

                    // ── YENİ: Süre bilgileri ───────────────────────────────────────
                    SeyahatSaat = servis.SeyahatSaat,
                    SeyahatDakika = servis.SeyahatDakika,
                    CalismaSaat = servis.CalismaSaat,
                    CalismaDakika = servis.CalismaDakika,

                    // ── YENİ: Legacy serbest metin parça alanı ─────────────────────
                    YedekParcalarText = servis.YedekParcalar,

                    Mudahaleler = servis.Mudahaleler?
                                            .OrderBy(m => m.Baslangic)
                                            .ToList() ?? new(),
                    ParcaHareketleri = servis.ParcaHareketleri?
                                            .OrderBy(p => p.Tarih)
                                            .ToList() ?? new()
                };
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Servis detayı yüklenirken hata. ServisId: {id}", id);
                TempData["Error"] = "Detay görüntülenemedi.";
                return RedirectToAction("Index");
            }
        }

        // ── Close ─────────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Close(int id, int kapatanId, bool force = false)
        {
            try
            {
                var servis = _servisService.GetById(id);
                if (servis == null)
                    return Json(new { success = false, message = "Servis bulunamadı." });

                var sessionUserId = GetSessionUserId();

                // ── YETKİ: admin veya kaydı yapan kapatabilir ────────────
                if (!IsAdmin() && servis.KaydiYapanId != sessionUserId)
                    return Json(new { success = false, message = "Bu servisi kapatma yetkiniz yok." });

                var hasOpen = servis.Mudahaleler?.Any(m => m.Bitis == null) == true;
                if (hasOpen && !force)
                    return Json(new { success = false, message = "Açık müdahale var. Bitirin veya zorla kapatın." });

                _servisService.CloseServis(id, sessionUserId, DateTime.Now);
                var pdfUrl = Url.Action("Pdf", "Servis", new { id }, Request.Scheme);
                return Json(new { success = true, message = "Servis kapatıldı.", pdfUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Close hata. ServisId: {id}", id);
                return Json(new { success = false, message = "Servis kapatılamadı." });
            }
        }

        // ── QuickClose ────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult QuickClose(int id)
        {
            try
            {
                var servis = _servisService.GetById(id);
                if (servis == null)
                    return Json(new { success = false, message = "Servis bulunamadı." });

                var sessionUserId = GetSessionUserId();

                // ── YETKİ: admin veya kaydı yapan kapatabilir ────────────
                if (!IsAdmin() && servis.KaydiYapanId != sessionUserId)
                    return Json(new { success = false, message = "Bu servisi kapatma yetkiniz yok." });

                var hasOpen = servis.Mudahaleler?.Any(m => m.Bitis == null) == true;
                if (hasOpen)
                    return Json(new { success = false, message = "Açık müdahale var. Önce bitirin." });

                var finalId = sessionUserId > 0 ? sessionUserId : (servis.KaydiYapanId ?? 0);
                _servisService.CloseServis(id, finalId, DateTime.Now);
                return Json(new { success = true, message = "Servis kapatıldı." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "QuickClose hata. ServisId: {id}", id);
                return Json(new { success = false, message = "Kapatma başarısız." });
            }
        }

        // ── PDF ───────────────────────────────────────────────────────────
        [HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Pdf(int id)
        {
            var servis = _servisService.GetById(id);
            if (servis == null) return NotFound();

            var sessionUserId = GetSessionUserId();

            // ── YETKİ: admin veya kaydı yapan PDF alabilir ───────────────
            if (!IsAdmin() && servis.KaydiYapanId != sessionUserId)
            {
                TempData["Error"] = "Bu servisin PDF'ini alma yetkiniz yok.";
                return RedirectToAction("Index");
            }

            var pdfBytes = _pdfService.GenerateServisRaporu(id);
            Response.Headers["Content-Disposition"] = $"inline; filename=\"{servis.FormNo}.pdf\"";
            return File(pdfBytes, "application/pdf");
        }

        // ── GetOpenServislerByKurum ───────────────────────────────────────
        [HttpGet]
        public IActionResult GetOpenServislerByKurum([FromQuery] int kurumId)
        {
            if (kurumId <= 0)
                return Ok(new { success = false, message = "Kurum seçiniz.", items = Array.Empty<object>() });
            try
            {
                var list = _servisService.GetActive()
                    .Where(s => s.KurumId == kurumId)
                    .OrderByDescending(s => s.KayitTarihi)
                    .Select(s => new {
                        id = s.Id,
                        formNo = s.FormNo,
                        cihaz = s.Cihaz?.CihazAdi ?? s.CihazAdiArsiv ?? "Cihaz",
                        seriNo = s.Cihaz?.SeriNo ?? s.CihazSeriNoArsiv ?? "-",
                        durum = s.Durum?.Ad ?? "-",
                        kayitTarihi = s.KayitTarihi.HasValue ? s.KayitTarihi.Value.ToString("dd.MM.yyyy HH:mm") : "-"
                    }).ToList();
                return Ok(new { success = true, items = list });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetOpenServislerByKurum hata. KurumId: {id}", kurumId);
                return StatusCode(500, new { success = false, message = "Açık servisler alınamadı.", items = Array.Empty<object>() });
            }
        }

        // ── EditModal ─────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult EditModal(int id)
        {
            var servis = _servisService.GetById(id);
            if (servis == null) return NotFound();

            var vm = new ServisEditViewModel
            {
                Id = servis.Id,
                FormNo = servis.FormNo,
                KurumId = servis.KurumId,
                CihazId = servis.CihazId,
                CagriNedeniId = servis.CagriNedeniId,
                ProblemAciklamaId = servis.ProblemAciklamaId,
                DurumId = servis.DurumId,
                PersonelId = servis.PersonelId,
                Detay = servis.Detay,
                YapilanIsler = servis.YapilanIsler,
                Aciklama = servis.Aciklama,
                LabPersonelAdi = servis.LabPersonelAdi,
                CagriAlinmaTarih = servis.CagriAlinmaTarih,
                CalismaBaslangic = servis.CalismaBaslangic,
                CozumTarihi = servis.CozumTarihi,
                CalismaDakika = servis.CalismaDakika,
                SeyahatDakika = servis.SeyahatDakika,
                Hastaneler = _hastaneService.GetAllHastaneler().OrderBy(h => h.HastaneAdi).ToList(),
                CagriNedenleri = _cagriNedeniService.GetAll(),
                ProblemAciklamalari = _problemAciklamaService.GetAll(),
                Durumlar = _durumService.GetAll(),
                Personeller = _kullaniciService.GetAktifKullanicilar(),
            };

            var cq = _cihazService.GetAllCihazlar().AsQueryable();
            if (vm.KurumId > 0) cq = cq.Where(c => c.HastaneId == vm.KurumId);
            vm.Cihazlar = cq.Select(c => new SelectListItem
            {
                Value = c.CihazId.ToString(),
                Text = $"{c.CihazAdi} - {c.SeriNo}",
                Selected = c.CihazId == vm.CihazId
            }).ToList();

            return PartialView("_ServisEditModal", vm);
        }

        // ── Edit POST ─────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(ServisEditPostModel model)
        {
            if (model.Id <= 0)
                return Json(new { success = false, message = "Geçersiz servis." });

            try
            {
                var servis = _servisService.GetById(model.Id);
                if (servis == null)
                    return Json(new { success = false, message = "Servis bulunamadı." });

                var sessionUserId = GetSessionUserId();

                // ── YETKİ: admin veya kaydı yapan düzenleyebilir ─────────
                if (!IsAdmin() && servis.KaydiYapanId != sessionUserId)
                    return Json(new { success = false, message = "Bu servisi düzenleme yetkiniz yok." });

                servis.KurumId = model.KurumId;
                servis.CihazId = model.CihazId;
                servis.CagriNedeniId = model.CagriNedeniId;
                servis.ProblemAciklamaId = model.ProblemAciklamaId;
                servis.DurumId = model.DurumId;
                servis.PersonelId = model.PersonelId;
                servis.Detay = model.Detay;
                servis.YapilanIsler = model.YapilanIsler;
                servis.Aciklama = model.Aciklama;
                servis.LabPersonelAdi = model.LabPersonelAdi;
                servis.CagriAlinmaTarih = model.CagriAlinmaTarih ?? servis.CagriAlinmaTarih;
                servis.CalismaBaslangic = model.CalismaBaslangic ?? servis.CalismaBaslangic;
                servis.CozumTarihi = model.CozumTarihi ?? servis.CozumTarihi;
                servis.CalismaDakika = model.CalismaDakika ?? servis.CalismaDakika;
                servis.SeyahatDakika = model.SeyahatDakika ?? servis.SeyahatDakika;
                servis.Islem = "Güncellendi";
                servis.IslemTarih = DateTime.Now;

                _servisService.Update(servis);
                return Json(new { success = true, message = "Servis güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Edit hata. ServisId: {id}", model.Id);
                return Json(new { success = false, message = "Güncelleme başarısız." });
            }
        }

        // ── DeleteConfirmModal ────────────────────────────────────────────
        [HttpGet]
        public IActionResult DeleteConfirmModal(int id)
        {
            var servis = _servisService.GetById(id);
            if (servis == null) return NotFound();
            return PartialView("_ServisDeleteConfirmModal", servis);
        }

        // ── Delete ────────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            try
            {
                var servis = _servisService.GetById(id);
                if (servis == null)
                    return Json(new { success = false, message = "Servis bulunamadı." });

                var sessionUserId = GetSessionUserId();

                // ── YETKİ: admin veya kaydı yapan silebilir ──────────────
                if (!IsAdmin() && servis.KaydiYapanId != sessionUserId)
                    return Json(new { success = false, message = "Bu servisi silme yetkiniz yok." });

                var hasOpen = servis.Mudahaleler?.Any(m => m.Bitis == null) == true;
                if (hasOpen)
                    return Json(new { success = false, message = "Açık müdahale varken servis silinemez." });

                _servisService.Delete(id);
                return Json(new { success = true, message = "Servis silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete hata. ServisId: {id}", id);
                return Json(new { success = false, message = "Silme işlemi başarısız." });
            }
        }
    }
}