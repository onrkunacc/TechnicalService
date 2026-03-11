using ComponentApp.Services.Interfaces;
using ComponentApp.Services.Services;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.Controllers
{
    public class StokController : Controller
    {
        private readonly IStokService _stokService;
        private readonly IParcaService _parcaService;

        public StokController(IStokService stokService, IParcaService parcaService)
        {
            _stokService = stokService;
            _parcaService = parcaService;
        }

        public IActionResult Index()
        {
            var stoklar = _stokService.GetAll();
            return View(stoklar);
        }

        public IActionResult YeniParca()
        {
            var model = new YeniParcaViewModel
            {
                Parcalar = _parcaService.GetAllParcalar().Select(p => new SelectListItem
                {
                    Value = p.ParcaId.ToString(),
                    Text = $"{p.ParcaTanimi} ({p.ParcaNo})"
                }).ToList(),
                Stoklar = _stokService.GetAll(),
                StokDurumlari = new List<SelectListItem>
                {
                    new SelectListItem { Text = "İstanbul - LSP",  Value = "ILSP" },
                    new SelectListItem { Text = "Denizli - LSP",   Value = "DLSP" },
                    new SelectListItem { Text = "Denizli - Sıfır", Value = "D0"   },
                    new SelectListItem { Text = "Antalya - Sıfır", Value = "A0"   },
                    new SelectListItem { Text = "Antalya - 2.El",  Value = "A2"   }
                }
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult YeniParca(int? ParcaId, string ParcaSeriNo, int Adet, string ActionType, string StokDurumu)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ParcaSeriNo) || Adet <= 0)
                {
                    TempData["ErrorMessage"] = "Lütfen geçerli değerler girin.";
                    return RedirectToAction("YeniParca");
                }

                if (ActionType == "Ekle")
                {
                    if (ParcaId == null)
                    {
                        TempData["ErrorMessage"] = "Parça seçilmedi.";
                        return RedirectToAction("YeniParca");
                    }

                    var parca = _parcaService.GetParcaById(ParcaId.Value);
                    if (parca == null)
                    {
                        TempData["ErrorMessage"] = "Seçilen parça bulunamadı.";
                        return RedirectToAction("YeniParca");
                    }

                    _stokService.ParcaEkle(parca.ParcaTanimi, ParcaSeriNo, Adet, StokDurumu);
                    TempData["SuccessMessage"] = "Parça başarıyla eklendi!";
                }
                else if (ActionType == "Cikar")
                {
                    _stokService.ParcaCikar(ParcaSeriNo, Adet);
                    TempData["SuccessMessage"] = "Parça başarıyla çıkarıldı!";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Hata oluştu: " + ex.Message;
                return RedirectToAction("YeniParca");
            }
        }

        [HttpPost]
        public IActionResult GuncelleAdet(string seriNo, string islem, string stokDurumu)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(seriNo))
                {
                    TempData["ErrorMessage"] = "Seri no boş olamaz.";
                    return RedirectToAction("Index");
                }

                // stokDurumu formdan gelir; gelmezse sadece seriNo ile bul
                var mevcutParca = string.IsNullOrWhiteSpace(stokDurumu)
                    ? _stokService.GetAll().FirstOrDefault(p => p.ParcaSeriNo == seriNo)
                    : _stokService.GetAll().FirstOrDefault(p => p.ParcaSeriNo == seriNo && p.StokDurumu == stokDurumu);

                if (mevcutParca == null)
                {
                    TempData["ErrorMessage"] = "Parça bulunamadı.";
                    return RedirectToAction("Index");
                }

                if (islem == "arttir")
                {
                    _stokService.ParcaEkle(mevcutParca.ParcaAdi, seriNo, 1, mevcutParca.StokDurumu);
                    TempData["SuccessMessage"] = "Parça adedi artırıldı.";
                }
                else if (islem == "azalt")
                {
                    _stokService.ParcaCikar(seriNo, 1);
                    TempData["SuccessMessage"] = "Parça adedi azaltıldı.";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"İşlem sırasında hata oluştu: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public JsonResult GetParcaNo(int parcaId)
        {
            var parca = _parcaService.GetAllParcalar()
                .FirstOrDefault(p => p.ParcaId == parcaId);

            if (parca == null)
                return Json(new { success = false });

            return Json(new { success = true, parcaNo = parca.ParcaNo });
        }
    }
}
