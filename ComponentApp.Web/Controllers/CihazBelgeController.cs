
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class CihazBelgeController : Controller
    {
        private readonly ICihazBelgeService _belgeService;
        private readonly ILogger<CihazBelgeController> _logger;

        public CihazBelgeController(
            ICihazBelgeService belgeService,
            ILogger<CihazBelgeController> logger)
        {
            _belgeService = belgeService;
            _logger = logger;
        }

        // ── GET /CihazBelge/List?cihazId=5 ──────────────────────────────
        [HttpGet]
        public async Task<IActionResult> List(int cihazId)
        {
            var list = await _belgeService.GetByCihazIdAsync(cihazId);

            var result = list.Select(b => new
            {
                id = b.CihazBelgeId,
                belgeAdi = b.BelgeAdi,
                belgeTuru = b.BelgeTuru,
                orijinalAd = b.OrijinalDosyaAdi,
                uzanti = b.DosyaUzantisi,
                boyut = FormatFileSize(b.BoyutByte),
                yukleyen = b.YukleyenKullanici != null
                                  ? $"{b.YukleyenKullanici.Isim} {b.YukleyenKullanici.Soyisim}"
                                  : "—",
                yuklemeTarihi = b.YuklemeTarihi.ToString("dd.MM.yyyy HH:mm")
            });

            return Json(result);
        }

        // ── POST /CihazBelge/Upload ──────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(
            [FromForm] int cihazId,
            [FromForm] string belgeTuru,
            [FromForm] string belgeAdi,
            IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "Dosya seçilmedi." });

            if (string.IsNullOrWhiteSpace(belgeTuru))
                return Json(new { success = false, message = "Belge türü seçilmedi." });

            try
            {
                var kullaniciId = HttpContext.Session.GetInt32("UserId");
                await _belgeService.UploadAsync(cihazId, file, belgeTuru, belgeAdi, kullaniciId);
                return Json(new { success = true, message = "Belge yüklendi." });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Belge yükleme hatası. CihazId: {CihazId}", cihazId);
                return Json(new { success = false, message = "Yükleme sırasında hata oluştu." });
            }
        }

        // ── GET /CihazBelge/Download/5 ───────────────────────────────────
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Download(int id)
        {
            try
            {
                var (stream, contentType, fileName) = await _belgeService.DownloadAsync(id);
                return File(stream, contentType, fileName);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Belge bulunamadı.");
            }
            catch (FileNotFoundException)
            {
                return NotFound("Dosya diskde bulunamadı.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Belge indirme hatası. BelgeId: {Id}", id);
                return StatusCode(500, "İndirme sırasında hata oluştu.");
            }
        }

        // ── POST /CihazBelge/Delete ──────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromForm] int id)
        {
            try
            {
                await _belgeService.SoftDeleteAsync(id);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Belge silme hatası. BelgeId: {Id}", id);
                return Json(new { success = false, message = "Silme işlemi başarısız." });
            }
        }

        // ── GET /CihazBelge/Turler — dropdown için ───────────────────────
        [HttpGet]
        public IActionResult Turler()
        {
            return Json(CihazBelgeTuru.Tumü.Select(t => new { value = t, text = t }));
        }

        private static string FormatFileSize(long bytes)
        {
            if (bytes >= 1_048_576) return $"{bytes / 1_048_576.0:F1} MB";
            if (bytes >= 1_024) return $"{bytes / 1_024.0:F0} KB";
            return $"{bytes} B";
        }
    }
}
