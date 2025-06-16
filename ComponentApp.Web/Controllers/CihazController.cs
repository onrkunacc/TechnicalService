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

        public CihazController(ICihazService cihazService, IHastaneService hastaneService)
        {
            _cihazService = cihazService;
            _hastaneService = hastaneService;
        }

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
                    HastaneId = c.HastaneId,
                    HastaneAdi = c.Hastane?.HastaneAdi ?? "Bilinmiyor"
                }).ToList();

                return View(viewModels);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Cihaz listesi yüklenemedi: " + ex.Message;
                return View(new List<CihazViewModel>());
            }
        }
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

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Sayfa yüklenemedi: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
        [RoleCheck("admin")]
        [HttpPost]
        public IActionResult Create(CihazViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.Hastaneler = _hastaneService.GetAllHastaneler()
                        .Select(h => new SelectListItem
                        {
                            Value = h.HastaneId.ToString(),
                            Text = h.HastaneAdi
                        }).ToList();

                    return View(model);
                }

                var cihaz = new Cihaz
                {
                    CihazAdi = model.CihazAdi,
                    SeriNo = model.SeriNo,
                    HastaneId = model.HastaneId
                };

                _cihazService.AddCihaz(cihaz);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Cihaz eklenirken hata oluştu: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
        [RoleCheck("admin")]
        public IActionResult Edit(int id)
        {
            try
            {
                var cihaz = _cihazService.GetCihazById(id);
                if (cihaz == null) return NotFound();

                var model = new CihazViewModel
                {
                    CihazId = cihaz.CihazId,
                    CihazAdi = cihaz.CihazAdi,
                    SeriNo = cihaz.SeriNo,
                    HastaneId = cihaz.HastaneId,
                    Hastaneler = _hastaneService.GetAllHastaneler()
                        .Select(h => new SelectListItem
                        {
                            Value = h.HastaneId.ToString(),
                            Text = h.HastaneAdi
                        }).ToList()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Düzenleme sayfası yüklenemedi: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
        [RoleCheck("admin")]
        [HttpPost]
        public IActionResult Edit(CihazViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.Hastaneler = _hastaneService.GetAllHastaneler()
                        .Select(h => new SelectListItem
                        {
                            Value = h.HastaneId.ToString(),
                            Text = h.HastaneAdi
                        }).ToList();

                    return View(model);
                }

                var cihaz = _cihazService.GetCihazById(model.CihazId);
                if (cihaz == null) return NotFound();

                cihaz.CihazAdi = model.CihazAdi;
                cihaz.SeriNo = model.SeriNo;
                cihaz.HastaneId = model.HastaneId;

                _cihazService.UpdateCihaz(cihaz);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Cihaz güncellenirken hata oluştu: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
        [RoleCheck("admin")]
        public IActionResult Delete(int id)
        {
            try
            {
                var cihaz = _cihazService.GetCihazById(id);
                if (cihaz == null) return NotFound();

                _cihazService.DeleteCihaz(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Cihaz silinirken hata oluştu: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
        [RoleCheck("admin")]
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _cihazService.DeleteCihaz(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Silme işlemi başarısız: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}
