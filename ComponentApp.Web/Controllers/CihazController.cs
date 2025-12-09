using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.Filters;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.Controllers
{
    public class CihazController : Controller
    {
        private readonly ICihazService _cihazService;
        private readonly IHastaneService _hastaneService;
        private readonly ILogger<CihazController> _logger;

        public CihazController(ICihazService cihazService, IHastaneService hastaneService, ILogger<CihazController> logger)
        {
            _cihazService = cihazService;
            _hastaneService = hastaneService;
            _logger = logger;
        }

        // Cihaz Listesi
        public IActionResult Index()
        {
            try
            {
                var cihazlar = _cihazService.GetAllCihazlar();

                var viewModels = cihazlar.Select(c => new CihazViewModel
                {
                    CihazId = c.CihazId,
                    CihazAdi = c.CihazAdi,
                    SeriNo = c.SeriNo,
                    Konum = c.Konum,
                    Durum = c.Durum,
                    HastaneAdi = c.Hastane?.HastaneAdi ?? "Bilinmiyor",
                    SonBakimTarihi = c.SonBakimTarihi,
                    AktifIslem = c.AktifIslem
                }).ToList();

                return View(viewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz listesi yüklenirken hata oluştu.");
                TempData["Error"] = "Cihaz listesi yüklenemedi.";
                return View(new List<CihazViewModel>());
            }
        }

        // Yeni Cihaz Ekleme Modal (GET)
        [HttpGet]
        [RoleCheck("admin")]
        public IActionResult Create()
        {
            try
            {
                var model = new CihazViewModel
                {
                    Hastaneler = _hastaneService.GetAllHastaneler()
                        .Select(h => new SelectListItem
                        {
                            Value = h.HastaneId.ToString(),
                            Text = h.HastaneAdi
                        }).ToList()
                };

                return PartialView("_CreateCihazModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz ekleme formu yüklenirken hata oluştu.");
                return StatusCode(500, "Form yüklenemedi.");
            }
        }

        // Yeni Cihaz Ekleme Modal (POST)
        [HttpPost]
        [RoleCheck("admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CihazViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Lütfen gerekli alanları doldurunuz."
                });
            }

            try
            {
                var cihaz = new Cihaz
                {
                    CihazAdi = model.CihazAdi,
                    SeriNo = model.SeriNo,
                    HastaneId = model.HastaneId,
                    Konum = model.Konum,
                    Durum = string.IsNullOrEmpty(model.Durum) ? "Aktif" : model.Durum,
                    AktifIslem = "Kayıt",
                    KayitTarihi = DateTime.Now
                };

                _cihazService.AddCihaz(cihaz);

                return Json(new
                {
                    success = true,
                    message = "Cihaz başarıyla kaydedildi."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Kayıt sırasında hata oluştu: " + ex.Message
                });
            }
        }

        // Cihaz Düzenleme Modal (GET)
        [HttpGet]
        [RoleCheck("admin")]
        public IActionResult Edit(int id)
        {
            try
            {
                var cihaz = _cihazService.GetCihazById(id);
                if (cihaz == null)
                    return NotFound();

                var model = new CihazViewModel
                {
                    CihazId = cihaz.CihazId,
                    CihazAdi = cihaz.CihazAdi,
                    SeriNo = cihaz.SeriNo,
                    Konum = cihaz.Konum,
                    Durum = cihaz.Durum,
                    HastaneId = cihaz.HastaneId,
                    AktifIslem = cihaz.AktifIslem,
                    Hastaneler = _hastaneService.GetAllHastaneler()
                        .Select(h => new SelectListItem
                        {
                            Value = h.HastaneId.ToString(),
                            Text = h.HastaneAdi
                        }).ToList()
                };

                return PartialView("_EditCihazModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Cihaz düzenleme formu yüklenemedi. Id: {id}");
                return StatusCode(500, "Form yüklenemedi.");
            }
        }

        // Cihaz Düzenleme Modal (POST)
        [HttpPost]
        [RoleCheck("admin")]
        public IActionResult Edit(CihazViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Gerekli alanlar eksik." });

            try
            {
                var cihaz = _cihazService.GetCihazById(model.CihazId);
                if (cihaz == null)
                    return Json(new { success = false, message = "Cihaz bulunamadı." });

                cihaz.CihazAdi = model.CihazAdi;
                cihaz.SeriNo = model.SeriNo;
                cihaz.Konum = model.Konum;
                cihaz.Durum = model.Durum;
                cihaz.HastaneId = model.HastaneId;
                cihaz.GuncellemeTarihi = DateTime.Now;
                cihaz.AktifIslem = "Bilgiler güncellendi";

                _cihazService.UpdateCihaz(cihaz);
                return Json(new { success = true, message = "Cihaz başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Cihaz güncellenirken hata oluştu. Id: {model.CihazId}");
                return Json(new { success = false, message = "Güncelleme başarısız." });
            }
        }

        // Cihaz Silme Modal
        [HttpPost]
        [RoleCheck("admin")]
        public IActionResult Delete(int id)
        {
            try
            {
                _cihazService.DeleteCihaz(id);
                return Json(new { success = true, message = "Cihaz silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Cihaz silinirken hata oluştu. Id: {id}");
                return Json(new { success = false, message = "Cihaz silinemedi." });
            }
        }

        // Cihaz Detay Modal
        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                var cihaz = _cihazService.GetCihazById(id);
                if (cihaz == null)
                    return NotFound();

                var model = new CihazViewModel
                {
                    CihazId = cihaz.CihazId,
                    CihazAdi = cihaz.CihazAdi,
                    SeriNo = cihaz.SeriNo,
                    Konum = cihaz.Konum,
                    Durum = cihaz.Durum,
                    AktifIslem = cihaz.AktifIslem,
                    SonBakimTarihi = cihaz.SonBakimTarihi,
                    HastaneAdi = cihaz.Hastane?.HastaneAdi ?? "Bilinmiyor"
                };

                return PartialView("_CihazDetailsModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Cihaz detayları yüklenirken hata oluştu. Id: {id}");
                return StatusCode(500, "Detay yüklenemedi.");
            }
        }
    }
}
