// File: ComponentApp.Web/Controllers/GenelBelgeController.cs
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    public class GenelBelgeController : Controller
    {
        private readonly IGenelBelgeService _service;
        private readonly ILogger<GenelBelgeController> _logger;

        private const long MAX_BOYUT = 25 * 1024 * 1024; // 25 MB
        private static readonly string[] IZIN_VERILEN_UZANTILAR =
            { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".png", ".jpg", ".jpeg", ".webp", ".txt", ".zip", ".rar" };

        public GenelBelgeController(IGenelBelgeService service, ILogger<GenelBelgeController> logger)
        {
            _service = service;
            _logger = logger;
        }

        private bool IsAdmin() =>
            string.Equals(HttpContext.Session.GetString("Rol"), "admin", StringComparison.OrdinalIgnoreCase);

        private int GetSessionUserId()
        {
            var id = HttpContext.Session.GetInt32("KullaniciId") ?? 0;
            if (id > 0) return id;
            int.TryParse(HttpContext.Session.GetString("UserId"), out var parsed);
            return parsed;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        // ── Liste (AJAX — dashboard widget ve panel için) ────────────────
        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            var list = await _service.GetAllAsync();
            var result = list.Select(b => new
            {
                id = b.Id,
                belgeAdi = b.BelgeAdi,
                orijinalAd = b.OrijinalAd,
                uzanti = b.Uzanti,
                boyut = FormatBoyut(b.BoyutBytes),
                yukleyen = b.YukleyenKullanici != null
                    ? $"{b.YukleyenKullanici.Isim} {b.YukleyenKullanici.Soyisim}" : "Bilinmiyor",
                yuklemeTarihi = b.YuklemeTarihi.ToString("dd.MM.yyyy HH:mm"),
                silinmeTarihi = b.SilinmeTarihi.HasValue ? b.SilinmeTarihi.Value.ToString("dd.MM.yyyy") : null,
                suresiz = !b.SilinmeTarihi.HasValue,
                isImage = new[] { ".png", ".jpg", ".jpeg", ".webp" }.Contains(b.Uzanti),
                isPdf = b.Uzanti == ".pdf",
                aciklama = b.Aciklama
            });
            return Json(result);
        }

        // ── Yeni belge sayısı (bildirim badge'i) ──────────────────────────
        [HttpGet]
        public async Task<IActionResult> YeniSayisi()
        {
            var userId = GetSessionUserId();
            if (userId <= 0) return Json(new { count = 0 });
            var count = await _service.GetYeniSayisiAsync(userId);
            return Json(new { count });
        }

        // ── Panel açılınca "görüldü" işaretle ────────────────────────────
        [HttpPost]
        public async Task<IActionResult> MarkGorundu()
        {
            var userId = GetSessionUserId();
            if (userId > 0) await _service.MarkGorunduAsync(userId);
            return Json(new { success = true });
        }

        // ── Yükleme — SADECE ADMİN ────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(
            IFormFile file, string belgeAdi, string? silinmeTarihi, string? aciklama)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "Bu işlem için yetkiniz yok." });

            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "Dosya seçilmedi." });

            if (file.Length > MAX_BOYUT)
                return Json(new { success = false, message = "Dosya boyutu 25 MB'ı aşamaz." });

            var uzanti = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!IZIN_VERILEN_UZANTILAR.Contains(uzanti))
                return Json(new { success = false, message = "Bu dosya türüne izin verilmiyor." });

            DateTime? silTarih = null;
            if (!string.IsNullOrWhiteSpace(silinmeTarihi))
            {
                if (DateTime.TryParse(silinmeTarihi, out var parsed))
                {
                    if (parsed.Date <= DateTime.Today)
                        return Json(new { success = false, message = "Silinme tarihi bugünden ileri bir tarih olmalıdır." });
                    silTarih = parsed.Date.AddHours(23).AddMinutes(59); // gün sonunda sil
                }
            }
            // silinmeTarihi boşsa → süresiz (null kalır)

            try
            {
                using var stream = file.OpenReadStream();
                await _service.UploadAsync(
                    stream, file.FileName, belgeAdi, silTarih, aciklama, GetSessionUserId());

                return Json(new { success = true, message = "Belge başarıyla yüklendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Genel belge yüklenirken hata oluştu.");
                return Json(new { success = false, message = "Yükleme sırasında hata oluştu." });
            }
        }

        // ── İndirme — herkes ───────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            var belge = await _service.GetByIdAsync(id);
            if (belge == null) return NotFound();

            var path = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", "uploads", "genel-belgeler", belge.DosyaAdi);

            if (!System.IO.File.Exists(path)) return NotFound();

            var bytes = await System.IO.File.ReadAllBytesAsync(path);
            return File(bytes, "application/octet-stream", belge.OrijinalAd);
        }

        // ── Ön izleme (PDF/resim) ────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Preview(int id)
        {
            var belge = await _service.GetByIdAsync(id);
            if (belge == null) return NotFound();

            var path = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", "uploads", "genel-belgeler", belge.DosyaAdi);

            if (!System.IO.File.Exists(path)) return NotFound();

            var contentType = belge.Uzanti switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };

            var bytes = await System.IO.File.ReadAllBytesAsync(path);
            return File(bytes, contentType);
        }

        // ── Silme — SADECE ADMİN ──────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "Bu işlem için yetkiniz yok." });

            try
            {
                await _service.DeleteAsync(id);
                return Json(new { success = true, message = "Belge silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Genel belge silinirken hata oluştu. Id: {id}", id);
                return Json(new { success = false, message = "Silme başarısız." });
            }
        }

        private static string FormatBoyut(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            return $"{bytes / (1024.0 * 1024):F1} MB";
        }
    }
}