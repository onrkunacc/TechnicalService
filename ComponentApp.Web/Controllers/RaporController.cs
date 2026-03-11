using ComponentApp.Common.DTO;
using ComponentApp.Data.Context;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class RaporController : Controller
    {
        private readonly ComponentAppDbContext _context;
        private readonly IRaporPdfService _raporPdfService;

        public RaporController(ComponentAppDbContext context, IRaporPdfService raporPdfService)
        {
            _context = context;
            _raporPdfService = raporPdfService;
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

                // Seri no listesi: cihaz filtresi varsa ona özel, yoksa tümü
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
                    : "Cihaz")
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
                    Cihaz = x.Cihaz != null ? (x.Cihaz.CihazAdi ?? "-") : "-",
                    SeriNo = x.Cihaz != null ? (x.Cihaz.SeriNo ?? "-") : "-",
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
                    : "Cihaz")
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
                    Cihaz = x.Cihaz != null ? (x.Cihaz.CihazAdi ?? "-") : "-",
                    SeriNo = x.Cihaz != null ? (x.Cihaz.SeriNo ?? "-") : "-",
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
                q = q.Where(x => x.Cihaz != null && x.Cihaz.SeriNo == f.SeriNo);
            if (f.PersonelId.HasValue) q = q.Where(x => x.KaydiYapanId == f.PersonelId.Value);
            if (f.CagriNedeniId.HasValue) q = q.Where(x => x.CagriNedeniId == f.CagriNedeniId.Value);
            if (f.ProblemAciklamaId.HasValue) q = q.Where(x => x.ProblemAciklamaId == f.ProblemAciklamaId.Value);
            if (f.DurumId.HasValue) q = q.Where(x => x.DurumId == f.DurumId.Value);

            return q;
        }
    }
}