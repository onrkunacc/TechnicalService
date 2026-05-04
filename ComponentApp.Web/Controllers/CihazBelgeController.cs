// ComponentApp.Web/Controllers/CihazBelgeController.cs
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class CihazBelgeController : Controller
    {
        private readonly ICihazBelgeService _belgeService;
        private readonly ILogger<CihazBelgeController> _logger;

        public CihazBelgeController(ICihazBelgeService belgeService, ILogger<CihazBelgeController> logger)
        {
            _belgeService = belgeService;
            _logger = logger;
        }

        // GET /CihazBelge/List?cihazId=5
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
                mimeType = b.MimeType,
                boyut = FormatSize(b.BoyutByte),
                yukleyen = b.YukleyenKullanici != null
                                ? $"{b.YukleyenKullanici.Isim} {b.YukleyenKullanici.Soyisim}" : "—",
                yuklemeTarihi = b.YuklemeTarihi.ToString("dd.MM.yyyy HH:mm"),
                isImage = IsImage(b.DosyaUzantisi),
                isPdf = b.DosyaUzantisi == ".pdf"
            });
            return Json(result);
        }

        // GET /CihazBelge/Turler
        [HttpGet]
        public IActionResult Turler()
            => Json(CihazBelgeTuru.Tumü.Select(t => new { value = t, text = t }));

        // POST /CihazBelge/Upload
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(
            [FromForm] int cihazId,
            [FromForm] string belgeTuru,
            [FromForm] string belgeAdi,
            IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "Dosya secilmedi." });
            if (string.IsNullOrWhiteSpace(belgeTuru))
                return Json(new { success = false, message = "Belge turu secilmedi." });

            try
            {
                var kullaniciId = HttpContext.Session.GetInt32("UserId");
                await _belgeService.UploadAsync(cihazId, file, belgeTuru, belgeAdi, kullaniciId);
                return Json(new { success = true, message = "Belge yuklendi." });
            }
            catch (ArgumentException ex) { return Json(new { success = false, message = ex.Message }); }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Belge yukleme hatasi. CihazId:{CihazId}", cihazId);
                return Json(new { success = false, message = "Yukleme sirasinda hata olustu." });
            }
        }

        // GET /CihazBelge/Download/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Download(int id)
        {
            try
            {
                var (stream, contentType, fileName) = await _belgeService.DownloadAsync(id);
                return File(stream, contentType, fileName);
            }
            catch (KeyNotFoundException) { return NotFound("Belge bulunamadi."); }
            catch (FileNotFoundException) { return NotFound("Dosya diskde bulunamadi."); }
        }

        // GET /CihazBelge/Preview/5
        // Ön izleme: resim ve PDF için direkt URL döner, Word/Excel için indir
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Preview(int id)
        {
            try
            {
                var (stream, contentType, fileName) = await _belgeService.DownloadAsync(id);
                // inline göster (attachment değil)
                Response.Headers["Content-Disposition"] = $"inline; filename=\"{fileName}\"";
                return File(stream, contentType);
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (FileNotFoundException) { return NotFound(); }
        }

        // POST /CihazBelge/Delete
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromForm] int id)
        {
            try { await _belgeService.SoftDeleteAsync(id); return Json(new { success = true }); }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Belge silme hatasi. Id:{Id}", id);
                return Json(new { success = false, message = "Silme islemi basarisiz." });
            }
        }

        private static bool IsImage(string ext)
            => new[] { ".png", ".jpg", ".jpeg", ".webp" }.Contains(ext?.ToLowerInvariant());

        private static string FormatSize(long bytes)
        {
            if (bytes >= 1_048_576) return $"{bytes / 1_048_576.0:F1} MB";
            if (bytes >= 1_024) return $"{bytes / 1_024.0:F0} KB";
            return $"{bytes} B";
        }
    }
}
