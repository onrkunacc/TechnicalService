using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    public class StokController : Controller
    {
        private readonly IStokService _stokService;

        public StokController(IStokService stokService)
        {
            _stokService = stokService;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var stoklar = _stokService.GetAll();
            return View(stoklar);
        }

        [HttpPost]
        public IActionResult ParcaEkleCikar(string ParcaAdi, string ParcaSeriNo, int Adet, string action)
        {
            if (action == "Ekle")
            {
                _stokService.ParcaEkle(ParcaAdi, ParcaSeriNo, Adet);
                TempData["SuccessMessage"] = "Parça başarıyla eklendi!";
            }
            else if (action == "Çıkar")
            {
                _stokService.ParcaCikar(ParcaSeriNo, Adet);
                TempData["SuccessMessage"] = "Parça başarıyla çıkarıldı!";
            }

            return RedirectToAction("Index");
        }
    }
}
