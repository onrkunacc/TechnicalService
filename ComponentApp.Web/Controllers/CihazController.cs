// File: ComponentApp.Web/Controllers/CihazController.cs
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

        public CihazController(
            ICihazService cihazService,
            IHastaneService hastaneService,
            ILogger<CihazController> logger)
        {
            _cihazService = cihazService;
            _hastaneService = hastaneService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            try
            {
                var rows = await _cihazService.GetCihazIndexRowsAsync(ct);

                var viewModels = rows.Select(c => new CihazViewModel
                {
                    CihazId = c.CihazId,
                    CihazAdi = c.CihazAdi,
                    SeriNo = c.SeriNo,
                    Konum = c.Konum,
                    Durum = c.Durum,
                    HastaneId = c.HastaneId,
                    HastaneAdi = c.HastaneAdi,
                    AktifIslem = c.AktifIslem,

                    Employment = c.Employment,
                    ModuleType = c.ModuleType,
                    InstallDate = c.InstallDate,
                    ImportDate = c.ImportDate,
                    IsRefurb = c.IsRefurb,
                    City = c.City,
                    ProductionAgeYears = c.ProductionAgeYears,
                    ImportAgeYears = c.ImportAgeYears,

                    // ✅ artık servis'ten geliyor
                    SonBakimTarihi = c.LastServiceDate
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

        [HttpGet]
        [RoleCheck("admin")]
        public IActionResult Create()
        {
            try
            {
                var model = new CihazViewModel
                {
                    Durum = "Aktif",
                    Hastaneler = _hastaneService.GetAllHastaneler()
                        .Select(h => new SelectListItem
                        {
                            Value = h.HastaneId.ToString(),
                            Text = h.HastaneAdi
                        })
                        .ToList()
                };

                return PartialView("_CreateCihazModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz ekleme formu yüklenirken hata oluştu.");
                return StatusCode(500, "Form yüklenemedi.");
            }
        }

        [HttpPost]
        [RoleCheck("admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CihazViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Lütfen gerekli alanları doldurunuz." });
            }

            try
            {
                var cihaz = new Cihaz
                {
                    CihazAdi = model.CihazAdi,
                    SeriNo = model.SeriNo,
                    HastaneId = model.HastaneId,
                    Konum = model.Konum,
                    Durum = string.IsNullOrWhiteSpace(model.Durum) ? "Aktif" : model.Durum,

                    Employment = model.Employment,
                    ModuleType = model.ModuleType,
                    InstallDate = model.InstallDate,
                    ManufactureDate = model.ManufactureDate,
                    ImportDate = model.ImportDate,
                    IsRefurb = model.IsRefurb,
                    City = model.City,

                    AktifIslem = "Kayıt",
                    KayitTarihi = DateTime.Now
                };

                _cihazService.AddCihaz(cihaz);

                return Json(new { success = true, message = "Cihaz başarıyla kaydedildi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz ekleme sırasında hata oluştu.");
                return Json(new { success = false, message = "Kayıt sırasında hata oluştu: " + ex.Message });
            }
        }

        // ✅ FIX: Edit(GET) artık tüm alanları dolduruyor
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

                    Employment = cihaz.Employment,
                    ModuleType = cihaz.ModuleType,
                    InstallDate = cihaz.InstallDate,
                    ManufactureDate = cihaz.ManufactureDate,
                    ImportDate = cihaz.ImportDate,
                    IsRefurb = cihaz.IsRefurb,
                    City = cihaz.City,
                    ProductionAgeYears = cihaz.ProductionAgeYears,
                    ImportAgeYears = cihaz.ImportAgeYears,

                    Hastaneler = _hastaneService.GetAllHastaneler()
                        .Select(h => new SelectListItem
                        {
                            Value = h.HastaneId.ToString(),
                            Text = h.HastaneAdi,
                            Selected = cihaz.HastaneId.HasValue && h.HastaneId == cihaz.HastaneId.Value
                        })
                        .ToList()
                };

                return PartialView("_EditCihazModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz düzenleme formu yüklenemedi. Id: {Id}", id);
                return StatusCode(500, "Form yüklenemedi.");
            }
        }

        [HttpPost]
        [RoleCheck("admin")]
        [ValidateAntiForgeryToken]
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

                cihaz.Employment = model.Employment;
                cihaz.ModuleType = model.ModuleType;
                cihaz.InstallDate = model.InstallDate;
                cihaz.ManufactureDate = model.ManufactureDate;
                cihaz.ImportDate = model.ImportDate;
                cihaz.IsRefurb = model.IsRefurb;
                cihaz.City = model.City;

                cihaz.GuncellemeTarihi = DateTime.Now;
                cihaz.AktifIslem = "Bilgiler güncellendi";

                _cihazService.UpdateCihaz(cihaz);

                return Json(new { success = true, message = "Cihaz başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz güncellenirken hata oluştu. Id: {Id}", model.CihazId);
                return Json(new { success = false, message = "Güncelleme başarısız." });
            }
        }

        [HttpPost]
        [RoleCheck("admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            try
            {
                _cihazService.DeleteCihaz(id);
                return Json(new { success = true, message = "Cihaz silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz silinirken hata oluştu. Id: {Id}", id);
                return Json(new { success = false, message = "Cihaz silinemedi." });
            }
        }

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
                    HastaneId = cihaz.HastaneId,
                    HastaneAdi = cihaz.Hastane?.HastaneAdi ?? "Bilinmiyor",
                    SonBakimTarihi = cihaz.SonBakimTarihi,
                    AktifIslem = cihaz.AktifIslem,

                    Employment = cihaz.Employment,
                    ModuleType = cihaz.ModuleType,
                    InstallDate = cihaz.InstallDate,
                    ManufactureDate = cihaz.ManufactureDate,
                    ImportDate = cihaz.ImportDate,
                    IsRefurb = cihaz.IsRefurb,
                    City = cihaz.City,
                    ProductionAgeYears = cihaz.ProductionAgeYears,
                    ImportAgeYears = cihaz.ImportAgeYears
                };

                return PartialView("_CihazDetailsModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz detayları yüklenirken hata oluştu. Id: {Id}", id);
                return StatusCode(500, "Detay yüklenemedi.");
            }
        }
    }
}
