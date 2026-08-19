// ComponentApp.Web/Controllers/CihazHaritaController.cs
using ComponentApp.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class CihazHaritaController : Controller
    {
        private readonly ComponentAppDbContext _context;

        public CihazHaritaController(ComponentAppDbContext context)
        {
            _context = context;
        }

        // GET /CihazHarita/Index — Admin sayfası
        [HttpGet("/CihazHarita/Index")]
        public IActionResult Index()
        {
            return View();
        }

        // GET /CihazHarita/SehirOzet — Şehir bazında cihaz sayısı (choropleth için)
        [HttpGet]
        public async Task<IActionResult> SehirOzet()
        {
            var cihazlar = await _context.Cihazlar
                .AsNoTracking()
                .Include(c => c.Hastane)
                .Where(c => c.Hastane != null)
                .ToListAsync();

            // City field'ı önce, yoksa HastaneAdi'nden şehir çıkar
            var sehirler = cihazlar
                .Select(c =>
                {
                    var sehir = c.City?.Trim();
                    if (string.IsNullOrEmpty(sehir) && c.Hastane?.HastaneAdi != null)
                        sehir = ExtractSehir(c.Hastane.HastaneAdi);
                    return new { c, sehir = NormalizeSehir(sehir) };
                })
                .Where(x => !string.IsNullOrEmpty(x.sehir))
                .GroupBy(x => x.sehir)
                .Select(g => new
                {
                    sehir = g.Key,
                    toplam = g.Count(),
                    modeller = g.GroupBy(x => x.c.CihazAdi)
                                .OrderByDescending(m => m.Count())
                                .Take(5)
                                .Select(m => new { ad = m.Key, adet = m.Count() })
                                .ToList()
                })
                .OrderByDescending(x => x.toplam)
                .ToList();

            return Json(sehirler);
        }

        // GET /CihazHarita/SehirDetay?sehir=İzmir — Şehirdeki cihaz + hastane detayları
        [HttpGet]
        public async Task<IActionResult> SehirDetay(string sehir)
        {
            if (string.IsNullOrEmpty(sehir))
                return BadRequest();

            var sehirNorm = NormalizeSehir(sehir);

            var cihazlar = await _context.Cihazlar
                .AsNoTracking()
                .Include(c => c.Hastane)
                .Where(c => c.Hastane != null)
                .ToListAsync();

            var filtered = cihazlar.Where(c =>
            {
                var s = c.City?.Trim();
                if (string.IsNullOrEmpty(s) && c.Hastane?.HastaneAdi != null)
                    s = ExtractSehir(c.Hastane.HastaneAdi);
                return NormalizeSehir(s) == sehirNorm;
            }).ToList();

            // Hastane bazında grupla
            var hastaneler = filtered
                .GroupBy(c => new
                {
                    id = c.HastaneId ?? 0,
                    adi = c.Hastane?.HastaneAdi ?? "Bilinmiyor",
                    enlem = c.Hastane?.Enlem,
                    boylam = c.Hastane?.Boylam
                })
                .Select(g => new
                {
                    hastaneId = g.Key.id,
                    hastaneAdi = g.Key.adi,
                    enlem = g.Key.enlem,
                    boylam = g.Key.boylam,
                    cihazSayisi = g.Count(),
                    cihazlar = g.OrderBy(c => c.CihazAdi).Select(c => new
                    {
                        id = c.CihazId,
                        adi = c.CihazAdi,
                        seriNo = c.SeriNo,
                        durum = c.Durum ?? "—",
                        konum = c.Konum ?? "—",
                        modül = c.ModuleType ?? "—"
                    }).ToList()
                })
                .OrderBy(h => h.hastaneAdi)
                .ToList();

            return Json(new
            {
                sehir = sehir,
                toplam = filtered.Count,
                hastaneler
            });
        }

        // ── Yardımcı metodlar ─────────────────────────────────────────────

        // HastaneAdi'nden şehir adı çıkar
        // Örn: "İzmir Menderes Devlet Hastanesi" → "İzmir"
        //      "Abbott Bakım Lab İST" → "İSTANBUL"
        private static string ExtractSehir(string hastaneAdi)
        {
            if (string.IsNullOrEmpty(hastaneAdi)) return "";

            // Bilinen kısaltma → şehir eşlemeleri
            var kisaltmalar = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"İST", "İstanbul"}, {"IST", "İstanbul"},
                {"ANK", "Ankara"},   {"İZM", "İzmir"},    {"IZM", "İzmir"},
                {"BRS", "Bursa"},    {"ADN", "Adana"},     {"ANT", "Antalya"},
                {"KON", "Konya"},    {"GZT", "Gaziantep"}, {"KYS", "Kayseri"},
                {"MER", "Mersin"},   {"DYB", "Diyarbakır"},{"HAT", "Hatay"},
                {"DNZ", "Denizli"},  {"ESK", "Eskişehir"}, {"SHF", "Şanlıurfa"},
                {"TRB", "Trabzon"},  {"VAN", "Van"},       {"SAM", "Samsun"},
            };

            // Kısaltma kontrolü — son kelime
            var parcalar = hastaneAdi.Trim().Split(' ');
            var sonKelime = parcalar.Last().Trim().ToUpper();
            if (kisaltmalar.TryGetValue(sonKelime, out var sehirKis)) return sehirKis;

            // İlk kelime şehir adı olabilir
            var ilkKelime = parcalar.First().Trim();
            if (ilkKelime.Length > 2) return ilkKelime;

            return "";
        }

        private static string NormalizeSehir(string? s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Trim()
                    .Replace("İ", "İ").Replace("I", "I")
                    .ToUpperInvariant()
                    .Replace("İ", "I").Replace("Ğ", "G")
                    .Replace("Ş", "S").Replace("Ç", "C")
                    .Replace("Ö", "O").Replace("Ü", "U");
        }
    }
}