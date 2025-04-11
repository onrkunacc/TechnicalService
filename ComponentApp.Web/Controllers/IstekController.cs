using ComponentApp.Common.Extensions;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Services.Services;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.Controllers
{
    //[Authorize]
    public class IstekController : Controller
    {
        private readonly IParcaService _parcaService;
        private readonly IKullaniciService _kullaniciService;
        private readonly IHastaneService _hastaneService;
        private readonly IIstekService _istekService;
        private readonly IAksiyonService _aksiyonService;
        private readonly ICihazService _cihazService;

        public IstekController(IParcaService parcaService, IKullaniciService kullaniciService, IHastaneService hastaneService, IIstekService istekService, IAksiyonService aksiyonService, ICihazService cihazService)
        {
            _parcaService = parcaService;
            _kullaniciService = kullaniciService;
            _hastaneService = hastaneService;
            _istekService = istekService;
            _aksiyonService = aksiyonService;
            _cihazService = cihazService;
        }

        //Istek Formu
        public IActionResult Create()
        {
            var model = new IstekViewModel
            {
                Parcalar = _parcaService.GetAllParcalar().Select(p => new SelectListItem
                {
                    Value = p.ParcaId.ToString(),
                    Text = $"{p.ParcaTanimi} ({p.ParcaNo})"
                }).ToList(),  // ToList() ekleyerek IEnumerable'dan list yapıyoruz

                Hastaneler = _hastaneService.GetAllHastaneler().Select(h => new SelectListItem
                {
                    Value = h.HastaneId.ToString(),
                    Text = h.HastaneAdi
                }).ToList(),

                Aksiyonlar = _aksiyonService.GetAllAksiyonlar().Select(a => new SelectListItem
                {
                    Value = a.AksiyonId.ToString(),
                    Text = a.AksiyonTanimi
                }).ToList(),

                Cihazlar = _cihazService.GetAllCihazlar().Select(c => new SelectListItem
                {
                    Value = c.CihazId.ToString(),
                    Text = $"{c.CihazAdi} - {c.SeriNo}"
                }).ToList(),
                Kullanicilar = _kullaniciService.GetAllKullanicilar().Select(k => new SelectListItem
                {
                    Value = k.KullaniciId.ToString(),
                    Text = $"{k.Isim} {k.Soyisim}"
                }).ToList()

            };

            return View(model);
        }
        [HttpPost]
        public IActionResult Create(IstekViewModel model)
        {
         
            if (model.ParcaId == null || model.HastaneId == null || model.AksiyonId == null)
            {
                ModelState.AddModelError("", "Dropdown seçeneklerinden birini seçmeniz gerekiyor.");
                return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList() });
            }



            // CihazSeriNo ile veritabanından CihazId'yi al
            var cihaz = _cihazService.GetAllCihazlar().FirstOrDefault(c => c.CihazId == model.CihazId);

            if (cihaz == null)
            {
                ModelState.AddModelError("", "Geçerli bir cihaz seri numarası girilmedi.");
                return View(model);  // Hata varsa formu yeniden göster
            }

            var istek = new Istek
            {
                ParcaId = model.ParcaId,
                HastaneId = model.HastaneId,
                AksiyonId = model.AksiyonId,
                CihazId = cihaz.CihazId, // CihazId veritabanından alındı
                Adet = model.Adet,
                Aciklama = model.Aciklama,
                CmsTicketNo = model.CmsTicketNo,
                KargoAdi = model.KargoAdi,
                FseStok = model.FseStok,
                Cost = model.Cost,
                IsteyenKullaniciId = model.IsteyenKullaniciId, // Örneğin, statik kullanıcı ID
                TarihSaat = DateTime.Now
            };

            try
            {
                _istekService.AddIstek(istek);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Veritabanına kayıt işlemi sırasında bir hata oluştu: " + ex.Message);
                return View(model);  // Hata varsa formu yeniden göster
            }
        }

        [HttpGet]
        public JsonResult GetParcalar(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                // Eğer term boşsa, bir hata mesajı dönebiliriz.
                return Json(new { success = false, message = "Arama kriteri boş." });
            }

            var parcalar = _parcaService.GetAllParcalar()
                .Where(p => p.ParcaTanimi.Contains(term) || p.ParcaNo.Contains(term))
                .Select(p => new SelectListItem
                {
                    Value = p.ParcaId.ToString(),
                    Text = $"{p.ParcaTanimi} ({p.ParcaNo})"
                }).ToList();

            return Json(parcalar);
        }

        [HttpGet]
        public JsonResult GetHastaneler(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                // Eğer term boşsa, bir hata mesajı dönebiliriz.
                return Json(new { success = false, message = "Arama kriteri boş." });
            }

            var hastaneler = _hastaneService.GetAllHastaneler()
                .Where(h => h.HastaneAdi.Contains(term)) // Arama kriteri
                .Select(h => new SelectListItem
                {
                    Value = h.HastaneId.ToString(),
                    Text = h.HastaneAdi
                }).ToList();

            return Json(hastaneler);
        }

        [HttpGet]
        public JsonResult GetAksiyonlar(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                // Eğer term boşsa, bir hata mesajı dönebiliriz.
                return Json(new { success = false, message = "Arama kriteri boş." });
            }
            var aksiyonlar = _aksiyonService.GetAllAksiyonlar()
                .Where(a => a.AksiyonTanimi.Contains(term)) // Arama kriteri
                .Select(a => new SelectListItem
                {
                    Value = a.AksiyonId.ToString(),
                    Text = a.AksiyonTanimi
                }).ToList();

            return Json(aksiyonlar);
        }

        [HttpGet]
        public JsonResult GetStokDurumu(int parcaId)
        {
            try
            {
                // Önce parça bilgilerini bul
                var parca = _parcaService.GetParcaById(parcaId);
                if (parca == null)
                {
                    return Json(new { success = false, message = "Parça bulunamadı." });
                }

                var stoklar = _parcaService.GetStokParcalar()
                    .Where(p => p.ParcaAdi.Trim().ToLower() == parca.ParcaTanimi.Trim().ToLower()
                             && p.ParcaSeriNo.Trim().ToLower() == parca.ParcaNo.Trim().ToLower())
                    .Select(p => new
                    {
                        parcaAdi = p.ParcaAdi,
                        parcaSeriNo = p.ParcaSeriNo,
                        adet = p.Adet
                    }).ToList();

                return Json(new { success = true, stoklar });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



    }
}