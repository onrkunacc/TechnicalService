using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.Filters;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    public class HastaneController : Controller
    {
        private readonly IHastaneService _hastaneService;

        public HastaneController(IHastaneService hastaneService)
        {
                _hastaneService = hastaneService;
        }

        public IActionResult Index()
        {
            try
            {
                var hastaneler = _hastaneService.GetAllHastaneler();
                return View(hastaneler);
            }
            catch (Exception ex)
            {
                TempData["ErrorMesssage"] = $"Hastane listesi yüklenirken hata oluştu : {ex.Message}";
                return View(new List<Hastane>());
            }
        }
        [RoleCheck("admin")]
        public IActionResult Create() => View(new HastaneViewModel());
        [RoleCheck("admin")]
        [HttpPost]
        public IActionResult Create(HastaneViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var hastane = new Hastane
                {
                    HastaneAdi = model.HastaneAdi,
                    Yetkili = model.Yetkili,
                    Telefon = model.Telefon
                };

                _hastaneService.AddHastane(hastane);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Hastane eklenirken hata oluştu : {ex.Message}";
                return View(model);
            }
        }

        [RoleCheck("admin")]
        public IActionResult Edit(int id)
        {
            try
            {
                var hastane = _hastaneService.GetHastaneById(id);
                if (hastane == null)
                    return NotFound();

                var model = new HastaneViewModel
                {
                    HastaneId = hastane.HastaneId,
                    HastaneAdi = hastane.HastaneAdi,
                    Yetkili = hastane.Yetkili,
                    Telefon = hastane.Telefon
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Hastane bilgisi alınamadı : {ex.Message}";
                return RedirectToAction("Index");
            }
        }
        [RoleCheck("admin")]
        [HttpPost]
        public IActionResult Edit(HastaneViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var hastane = new Hastane
                {
                    HastaneId = model.HastaneId,
                    HastaneAdi = model.HastaneAdi,
                    Yetkili = model.Yetkili,
                    Telefon = model.Telefon
                };

                _hastaneService.UpdateHastane(hastane);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Güncelleme sırasında hata oluştu: {ex.Message}";
                return View(model);
            }
        }
        [RoleCheck("admin")]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _hastaneService.DeleteHastane(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Silme işlemi sırasında hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
        [RoleCheck("admin")]
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _hastaneService.DeleteHastane(id);
                TempData["SuccessMessage"] = "Hastane başarıyla silindi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Silme işlemi sırasında hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
