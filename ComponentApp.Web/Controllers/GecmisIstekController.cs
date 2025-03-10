using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    public class GecmisIstekController : Controller
    {
        private readonly IGecmisIstekService _gecmisIstekService;

        public GecmisIstekController(IGecmisIstekService gecmisIstekService)
        {
            _gecmisIstekService = gecmisIstekService;
        }

        // Geçmiş İstekleri Listele
        public IActionResult Index()
        {
            var gecmisIstekler = _gecmisIstekService.GetAll();
            return View(gecmisIstekler);
        }

        // Geçmiş İstek Detayları (ID'ye göre)
        public IActionResult Details(int id)
        {
            var gecmisIstek = _gecmisIstekService.GetById(id);
            if (gecmisIstek == null)
            {
                return NotFound();
            }
            return View(gecmisIstek);
        }

        // Yeni Geçmiş İstek Ekleme Sayfası
        public IActionResult Create()
        {
            return View();
        }

        // Yeni Geçmiş İstek Ekleme POST Methodu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GecmisIstek gecmisIstek)
        {
            if (ModelState.IsValid)
            {
                gecmisIstek.TarihSaat = DateTime.Now;
                _gecmisIstekService.AddGecmisIstek(gecmisIstek);
                return RedirectToAction(nameof(Index));
            }
            return View(gecmisIstek);
        }

        // Geçmiş İstek Düzenleme Sayfası
        public IActionResult Edit(int id)
        {
            var gecmisIstek = _gecmisIstekService.GetById(id);
            if (gecmisIstek == null)
            {
                return NotFound();
            }
            return View(gecmisIstek);
        }

        // Geçmiş İstek Düzenleme POST Methodu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, GecmisIstek gecmisIstek)
        {
            if (id != gecmisIstek.GecmisIstekId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _gecmisIstekService.UpdateGecmisIstek(gecmisIstek);
                }
                catch (Exception)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(gecmisIstek);
        }

        // Geçmiş İstek Silme Sayfası
        public IActionResult Delete(int id)
        {
            var gecmisIstek = _gecmisIstekService.GetById(id);
            if (gecmisIstek == null)
            {
                return NotFound();
            }
            return View(gecmisIstek);
        }

        // Geçmiş İstek Silme POST Methodu
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _gecmisIstekService.DeleteGecmisIstek(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
