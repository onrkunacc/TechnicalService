using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.Filters;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.Controllers
{
    public class YardimciBirimController : Controller
    {

        private readonly IYardimciBirimService _yardimciBirimService;
        private readonly IHastaneService _hastaneService;
        private readonly ILogger<YardimciBirimController> _logger;

        public YardimciBirimController(IYardimciBirimService yardimciBirimService, IHastaneService hastaneService, ILogger<YardimciBirimController> logger)
        {
            _yardimciBirimService = yardimciBirimService;
            _hastaneService = hastaneService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                var birimler = _yardimciBirimService.GetAllBirimler();
                var vmList = birimler.Select(b => new YardimciBirimViewModel
                {
                    Id = b.Id,
                    BirimAdi = b.BirimAdi,
                    Marka = b.Marka,
                    Model = b.Model,
                    SeriNo = b.SeriNo,
                    Durum = b.Durum,
                    Konum = b.Konum,
                    HastaneAdi = b.Hastane?.HastaneAdi ?? "Bilinmiyor",
                    KurulumTarihi = b.KurulumTarihi,
                    SonBakimTarihi = b.SonBakimTarihi,
                    Notlar = b.Notlar
                }).ToList();

                return View(vmList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yardımcı birimler listesi yüklenemedi.");
                TempData["Error"] = "Yardımcı birimler yüklenemedi.";
                return View(new List<YardimciBirimViewModel>());
            }
        }

        // Create Modal GET
        [HttpGet]
        [RoleCheck("admin")]
        public IActionResult Create()
        {
            var model = new YardimciBirimViewModel
            {
                Hastaneler = _hastaneService.GetAllHastaneler()
                    .Select(h => new SelectListItem
                    {
                        Value = h.HastaneId.ToString(),
                        Text = h.HastaneAdi
                    }).ToList()
            };
            return PartialView("_CreateYardimciBirimModal", model);
        }

        // Create Modal POST
        [HttpPost]
        [RoleCheck("admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind(Prefix = "")] YardimciBirimViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Zorunlu alanları doldurunuz." });

            try
            {
                var birim = new YardimciBirim
                {
                    BirimAdi = model.BirimAdi,
                    Marka = model.Marka,
                    Model = model.Model,
                    SeriNo = model.SeriNo,
                    HastaneId = model.HastaneId,
                    Durum = string.IsNullOrEmpty(model.Durum) ? "Aktif" : model.Durum,
                    Konum = model.Konum,
                    KurulumTarihi = model.KurulumTarihi ?? DateTime.Now,
                    SonBakimTarihi = model.SonBakimTarihi,
                    Notlar = model.Notlar
                };

                _yardimciBirimService.AddBirim(birim);

                return Json(new { success = true, message = "Yardımcı birim başarıyla eklendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yardımcı birim eklenirken hata oluştu.");
                return Json(new { success = false, message = "Ekleme işlemi sırasında hata oluştu." });
            }
        }

        // Edit Modal GET
        [HttpGet]
        [RoleCheck("admin")]
        public IActionResult Edit(int id)
        {
            var b = _yardimciBirimService.GetBirimById(id);
            if (b == null) return NotFound();

            var model = new YardimciBirimViewModel
            {
                Id = b.Id,
                BirimAdi = b.BirimAdi,
                Marka = b.Marka,
                Model = b.Model,
                SeriNo = b.SeriNo,
                Durum = b.Durum,
                Konum = b.Konum,
                HastaneId = b.HastaneId,
                KurulumTarihi = b.KurulumTarihi,
                SonBakimTarihi = b.SonBakimTarihi,
                Notlar = b.Notlar,
                Hastaneler = _hastaneService.GetAllHastaneler()
                    .Select(h => new SelectListItem
                    {
                        Value = h.HastaneId.ToString(),
                        Text = h.HastaneAdi
                    }).ToList()
            };
            return PartialView("_EditYardimciBirimModal", model);
        }

        // Edit Modal POST
        [HttpPost]
        [RoleCheck("admin")]
        public IActionResult Edit(YardimciBirimViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Eksik veya hatalı alanlar var." });

            try
            {
                var birim = _yardimciBirimService.GetBirimById(model.Id);
                if (birim == null)
                    return Json(new { success = false, message = "Birim bulunamadı." });

                birim.BirimAdi = model.BirimAdi;
                birim.Marka = model.Marka;
                birim.Model = model.Model;
                birim.SeriNo = model.SeriNo;
                birim.Durum = model.Durum;
                birim.Konum = model.Konum;
                birim.KurulumTarihi = model.KurulumTarihi;
                birim.SonBakimTarihi = model.SonBakimTarihi;
                birim.Notlar = model.Notlar;
                birim.HastaneId = model.HastaneId;

                _yardimciBirimService.UpdateBirim(birim);

                return Json(new { success = true, message = "Yardımcı birim başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Birim güncellenirken hata oluştu. Id: {model.Id}");
                return Json(new { success = false, message = "Güncelleme başarısız." });
            }
        }

        // Delete
        [HttpPost]
        [RoleCheck("admin")]
        public IActionResult Delete(int id)
        {
            try
            {
                _yardimciBirimService.DeleteBirim(id);
                return Json(new { success = true, message = "Yardımcı birim silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Birim silinirken hata oluştu. Id: {id}");
                return Json(new { success = false, message = "Silme işlemi başarısız." });
            }
        }

        // Details
        [HttpGet]
        public IActionResult Details(int id)
        {
            var b = _yardimciBirimService.GetBirimById(id);
            if (b == null) return NotFound();

            var vm = new YardimciBirimViewModel
            {
                Id = b.Id,
                BirimAdi = b.BirimAdi,
                Marka = b.Marka,
                Model = b.Model,
                SeriNo = b.SeriNo,
                Durum = b.Durum,
                Konum = b.Konum,
                KurulumTarihi = b.KurulumTarihi,
                SonBakimTarihi = b.SonBakimTarihi,
                Notlar = b.Notlar,
                HastaneAdi = b.Hastane?.HastaneAdi ?? "Bilinmiyor"
            };
            return PartialView("_YardimciBirimDetailsModal", vm);
        }
    }
}
