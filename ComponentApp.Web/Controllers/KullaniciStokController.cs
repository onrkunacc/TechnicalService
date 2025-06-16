using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    public class KullaniciStokController : Controller
    {
        private readonly IKullaniciStokService _kullaniciStokService;
        private readonly IStokService _stokService;
        private readonly IKullaniciService _kullaniciService;

        public KullaniciStokController(IKullaniciStokService kullaniciStokService,IStokService stokService,IKullaniciService kullaniciService)
        {
            _stokService = stokService;
            _kullaniciStokService = kullaniciStokService;
            _kullaniciService = kullaniciService;

        }

        public IActionResult Index(int kullaniciId)
        {
            var kullaniciStok = _kullaniciStokService.GetStokByKullaniciId(kullaniciId).ToList();
            var stokParcalar = _stokService.GetAll().ToList();

            var kullanicilar = _kullaniciService.GetAllKullanicilar()
                .Where(k => k.Rol != null && k.Rol.RolAdi == "user")
                .ToList();

            ViewBag.KullaniciId = kullaniciId;
            ViewBag.Kullanicilar = kullanicilar;
            ViewBag.StokParcalar = stokParcalar;

            return View(kullaniciStok);
        }

        [HttpPost]
        public IActionResult KullaniciyaParcaEkle(int kullaniciId, string parcaSeriNo, int adet)
        {
            var stokParca = _stokService.GetAll().FirstOrDefault(s => s.ParcaSeriNo == parcaSeriNo);
            if (stokParca == null || stokParca.Adet < adet)
            {
                TempData["ErrorMessage"] = "Stokta yeterli parça bulunmuyor!";
                return RedirectToAction("Index", new { kullaniciId });
            }

            _kullaniciStokService.AddStokToKullanici(kullaniciId, stokParca.ParcaAdi, parcaSeriNo, adet);
            TempData["SuccessMessage"] = "Parça başarıyla kullanıcıya eklendi!";
            return RedirectToAction("Index", new { kullaniciId });
        }

        [HttpPost]
        public IActionResult KullaniciyaParcaCikar(int kullaniciId, string parcaSeriNo, int adet)
        {
            var result = _kullaniciStokService.RemoveStokFromKullanici(kullaniciId, parcaSeriNo, adet);
            if (!result)
            {
                TempData["ErrorMessage"] = "Stoktan çıkarma işlemi başarısız oldu!";
            }
            else
            {
                TempData["SuccessMessage"] = "Parça başarıyla çıkarıldı!";
            }
            return RedirectToAction("Index", new { kullaniciId });
        }
    }
}
