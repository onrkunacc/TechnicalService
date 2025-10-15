using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    public class MudahaleController : Controller
    {
        private readonly IServisService _servisService;
        private readonly IMudahaleService _mudahaleService;
        private readonly IMudahaleTipiService _mudahaleTipiService;
        private readonly IKullaniciService _kullaniciService;
        private readonly ILogger<MudahaleController> _logger;

        public MudahaleController(
            IServisService servisService,
            IMudahaleService mudahaleService,
            IMudahaleTipiService mudahaleTipiService,
            IKullaniciService kullaniciService,
            ILogger<MudahaleController> logger)
        {
            _servisService = servisService;
            _mudahaleService = mudahaleService;
            _mudahaleTipiService = mudahaleTipiService;
            _kullaniciService = kullaniciService;
            _logger = logger;
        }

        //  Müdahale Listesi
        [HttpGet]
        public IActionResult Index(int servisId)
        {
            try
            {
                var servis = _servisService.GetById(servisId);
                if (servis == null)
                {
                    TempData["Error"] = "Servis bulunamadı.";
                    return RedirectToAction("Index", "Servis");
                }

                var mudahaleler = _mudahaleService.GetByServisId(servisId);

                var viewModel = new MudahaleListViewModel
                {
                    ServisId = servis.Id,
                    ServisFormNo = servis.FormNo,
                    Mudahaleler = mudahaleler.ToList()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Müdahale listesi yüklenirken hata oluştu (ServisId: {servisId})");
                TempData["Error"] = "Müdahale listesi yüklenemedi.";
                return RedirectToAction("Index", "Servis");
            }
        }

        // 🟦 Yeni Müdahale Formu (Modal)
        [HttpGet]
        public IActionResult Create(int servisId)
        {
            try
            {
                var servis = _servisService.GetById(servisId);
                if (servis == null)
                    return NotFound();

                var vm = new MudahaleViewModel
                {
                    ServisId = servisId,
                    MudahaleTipleri = _mudahaleTipiService.GetAll(),
                    Personeller = _kullaniciService.GetAllKullanicilar()
                };

                return PartialView("_CreateMudahaleModal", vm); // Modal view
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Müdahale formu hazırlanırken hata oluştu.");
                return StatusCode(500, "Sunucu hatası");
            }
        }

        // 🟦 Yeni Müdahale Kaydı
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MudahaleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Lütfen tüm alanları doldurunuz." });
            }

            try
            {
                var mudahale = new ServisMudahale
                {
                    ServisId = model.ServisId,
                    PersonelId = model.PersonelId,
                    MudahaleEdenler = model.MudahaleEdenler,
                    TipId = model.TipId,
                    Baslangic = model.Baslangic,
                    Bitis = model.Bitis
                };

                _mudahaleService.Add(mudahale);

                return Json(new { success = true, message = "Müdahale başarıyla kaydedildi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Müdahale kaydı sırasında hata oluştu.");
                return Json(new { success = false, message = "Müdahale kaydı yapılamadı." });
            }
        }

        // 🟨 Müdahale Düzenleme (GET)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var mudahale = _mudahaleService.GetById(id);
                if (mudahale == null)
                    return NotFound();

                var vm = new MudahaleViewModel
                {
                    Id = mudahale.Id,
                    ServisId = mudahale.ServisId,
                    PersonelId = mudahale.PersonelId,
                    MudahaleEdenler = mudahale.MudahaleEdenler,
                    TipId = mudahale.TipId,
                    Baslangic = mudahale.Baslangic,
                    Bitis = mudahale.Bitis,
                    MudahaleTipleri = _mudahaleTipiService.GetAll(),
                    Personeller = _kullaniciService.GetAllKullanicilar()
                };

                return PartialView("_EditMudahaleModal", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Müdahale düzenleme formu hazırlanırken hata oluştu. Id: {id}");
                return StatusCode(500, "Sunucu hatası");
            }
        }

        // 🟨 Müdahale Düzenleme (POST)
        [HttpPost]
        public IActionResult Edit(MudahaleViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Lütfen gerekli alanları doldurun." });

            try
            {
                var mudahale = _mudahaleService.GetById(model.Id);
                if (mudahale == null)
                    return Json(new { success = false, message = "Müdahale bulunamadı." });

                mudahale.PersonelId = model.PersonelId;
                mudahale.MudahaleEdenler = model.MudahaleEdenler;
                mudahale.TipId = model.TipId;
                mudahale.Baslangic = model.Baslangic;
                mudahale.Bitis = model.Bitis;

                _mudahaleService.Update(mudahale);

                return Json(new { success = true, message = "Müdahale başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Müdahale güncelleme sırasında hata oluştu. Id: {model.Id}");
                return Json(new { success = false, message = "Güncelleme başarısız oldu." });
            }
        }

        // 🟥 Müdahale Silme
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _mudahaleService.Delete(id);
                return Json(new { success = true, message = "Müdahale başarıyla silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Müdahale silme sırasında hata oluştu. Id: {id}");
                return Json(new { success = false, message = "Silme işlemi başarısız oldu." });
            }
        }

        // 🟧 Müdahale Süre Hesaplama (AJAX)
        [HttpPost]
        public JsonResult CalculateWorkingTime(DateTime baslangic, DateTime bitis)
        {
            try
            {
                if (bitis < baslangic)
                    return Json(new { success = false, message = "Bitiş tarihi başlangıçtan önce olamaz." });

                var fark = bitis - baslangic;
                return Json(new
                {
                    success = true,
                    saat = (int)fark.TotalHours,
                    dakika = fark.Minutes
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Çalışma süresi hesaplanırken hata oluştu.");
                return Json(new { success = false, message = "Hesaplama yapılamadı." });
            }
        }
    }
}
