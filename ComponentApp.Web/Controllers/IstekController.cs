using ComponentApp.Common.Extensions;
using ComponentApp.Data.Context;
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
        private readonly ComponentAppDbContext _context;

        public IstekController(ComponentAppDbContext context, IParcaService parcaService, IKullaniciService kullaniciService, IHastaneService hastaneService, IIstekService istekService, IAksiyonService aksiyonService, ICihazService cihazService)
        {
            _parcaService = parcaService;
            _kullaniciService = kullaniciService;
            _hastaneService = hastaneService;
            _istekService = istekService;
            _aksiyonService = aksiyonService;
            _cihazService = cihazService;
            _context = context;
        }

        //Istek Formu
        public IActionResult Create()
        {
            var model = new IstekViewModel
            {
                Parcalar = _parcaService.GetAllParcalar()
                    .Select(p => new SelectListItem
                    {
                        Value = p.ParcaId.ToString(),
                        Text = $"{p.ParcaTanimi ?? "Tanımsız"} ({p.ParcaNo ?? "-"})"
                    }).ToList(),

                Hastaneler = _hastaneService.GetAllHastaneler()
                    .Select(h => new SelectListItem
                    {
                        Value = h.HastaneId.ToString(),
                        Text = h.HastaneAdi ?? "Tanımsız Hastane"
                    }).ToList(),

                Aksiyonlar = _aksiyonService.GetAllAksiyonlar()
                    .Select(a => new SelectListItem
                    {
                        Value = a.AksiyonId.ToString(),
                        Text = a.AksiyonTanimi ?? "Tanımsız Aksiyon"
                    }).ToList(),

                Cihazlar = _cihazService.GetAllCihazlar()
                    .Select(c => new SelectListItem
                    {
                        Value = c.CihazId.ToString(),
                        Text = $"{(c.CihazAdi ?? "Cihaz")} - {(c.SeriNo ?? "SeriNo Yok")}"
                    }).ToList(),

                Kullanicilar = _kullaniciService.GetAktifKullanicilar()
                    .Select(k => new SelectListItem
                    {
                        Value = k.KullaniciId.ToString(),
                        Text = $"{(k.Isim ?? "İsim Yok")} {(k.Soyisim ?? "")}".Trim()
                    }).ToList(),

                FseStoklar = _context.FseKullanicilar
                    .Select(f => new SelectListItem
                    {
                        Value = f.Id.ToString(),
                        Text = f.AdSoyad
                    }).ToList(),
                ParcaDurumlari = Enum.GetValues(typeof(ParcaDurumu))
                    .Cast<ParcaDurumu>()
                    .Select(d => new SelectListItem
                    {
                        Value = ((int)d).ToString(),
                        Text = d switch
                        {
                            ParcaDurumu.OnayBekliyor => "Onay Bekliyor",
                            ParcaDurumu.Onaylandi => "Onaylandı",
                            ParcaDurumu.YurtDisi => "Yurt Dışı",
                            _ => d.ToString()
                        }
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
                PrepareDropdowns(model);
                return View(model);
            }

            var cihaz = _cihazService.GetAllCihazlar().FirstOrDefault(c => c.CihazId == model.CihazId);

            if (cihaz == null)
            {
                ModelState.AddModelError("", "Geçerli bir cihaz seri numarası girilmedi.");
                PrepareDropdowns(model);
                return View(model);
            }

            var istek = new Istek
            {
                ParcaId = model.ParcaId,
                HastaneId = model.HastaneId,
                AksiyonId = model.AksiyonId,
                CihazId = cihaz.CihazId,
                Adet = model.Adet,
                Aciklama = model.Aciklama,
                CmsTicketNo = model.CmsTicketNo,
                ParcaDurumu = model.ParcaDurumu,
                FseKullaniciId = model.FseKullaniciId,
                Cost = model.Cost,
                IsteyenKullaniciId = model.IsteyenKullaniciId,
                TarihSaat = DateTime.Now
            };

            try
            {
                _istekService.AddIstek(istek);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "İstek kaydedilirken bir hata oluştu: " + ex.Message;
                PrepareDropdowns(model);
                return View(model);
            }
        }
        private void PrepareDropdowns(IstekViewModel model)
        {
            model.Parcalar = _parcaService.GetAllParcalar()
                .Select(p => new SelectListItem
                {
                    Value = p.ParcaId.ToString(),
                    Text = $"{p.ParcaTanimi ?? "Tanımsız"} ({p.ParcaNo ?? "-"})"
                }).ToList();

            model.Hastaneler = _hastaneService.GetAllHastaneler()
                .Select(h => new SelectListItem
                {
                    Value = h.HastaneId.ToString(),
                    Text = h.HastaneAdi ?? "Tanımsız Hastane"
                }).ToList();

            model.Aksiyonlar = _aksiyonService.GetAllAksiyonlar()
                .Select(a => new SelectListItem
                {
                    Value = a.AksiyonId.ToString(),
                    Text = a.AksiyonTanimi ?? "Tanımsız Aksiyon"
                }).ToList();

            model.Cihazlar = _cihazService.GetAllCihazlar()
                .Select(c => new SelectListItem
                {
                    Value = c.CihazId.ToString(),
                    Text = $"{c.CihazAdi ?? "Cihaz"} - {c.SeriNo ?? "SeriNo Yok"}"
                }).ToList();

            model.Kullanicilar = _kullaniciService.GetAktifKullanicilar()
                .Select(k => new SelectListItem
                {
                    Value = k.KullaniciId.ToString(),
                    Text = $"{k.Isim} {k.Soyisim}"
                }).ToList();

            model.FseStoklar = _context.FseKullanicilar
                .Select(f => new SelectListItem
                {
                    Value = f.Id.ToString(),
                    Text = f.AdSoyad
                }).ToList();

            model.ParcaDurumlari = Enum.GetValues(typeof(ParcaDurumu))
                   .Cast<ParcaDurumu>()
                   .Select(d => new SelectListItem
                   {
                       Value = ((int)d).ToString(),
                       Text = d switch
                       {
                           ParcaDurumu.OnayBekliyor => "Onay Bekliyor",
                           ParcaDurumu.Onaylandi => "Onaylandı",
                           ParcaDurumu.YurtDisi => "Yurt Dışı",
                           _ => d.ToString()
                       }
                   }).ToList();
        }

        [HttpGet]
        public JsonResult GetParcalar(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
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

        [HttpGet]
        public JsonResult GetCihazlarByHastane(int hastaneId)
        {
            var cihazlar = _cihazService.GetAllCihazlar()
                .Where(c => c.HastaneId == hastaneId)
                .Select(c => new SelectListItem
                {
                    Value = c.CihazId.ToString(),
                    Text = $"{c.CihazAdi ?? "Cihaz"} - {c.SeriNo ?? "SeriNo Yok"}"
                }).ToList();

            return Json(cihazlar);
        }
    }
}