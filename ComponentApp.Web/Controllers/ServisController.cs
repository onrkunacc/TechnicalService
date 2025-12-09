using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class ServisController : Controller
    {
        private readonly IServisService _servisService;
        private readonly IHastaneService _hastaneService;
        private readonly ICihazService _cihazService;
        private readonly ICagriNedeniService _cagriNedeniService;
        private readonly IProblemAciklamaService _problemAciklamaService;
        private readonly IDurumService _durumService;
        private readonly IKullaniciService _kullaniciService;
        private readonly ILogger<ServisController> _logger;

        public ServisController(
            IServisService servisService,
            IHastaneService hastaneService,
            ICihazService cihazService,
            ICagriNedeniService cagriNedeniService,
            IProblemAciklamaService problemAciklamaService,
            IDurumService durumService,
            IKullaniciService kullaniciService,
            ILogger<ServisController> logger)
        {
            _servisService = servisService;
            _hastaneService = hastaneService;
            _cihazService = cihazService;
            _cagriNedeniService = cagriNedeniService;
            _problemAciklamaService = problemAciklamaService;
            _durumService = durumService;
            _kullaniciService = kullaniciService;
            _logger = logger;
        }

        // Ana Sayfa: Devam eden ve kapanan servisler
        public IActionResult Index()
        {
            try
            {
                var viewModel = new ServisListViewModel
                {
                    DevamEdenServisler = _servisService.GetActive().ToList(),
                    KapanmisServisler = _servisService.GetClosed().ToList()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Servis listesi yüklenirken hata oluştu.");
                TempData["Error"] = "Servis listesi yüklenirken bir hata oluştu.";
                return RedirectToAction("Error", "Home");
            }
        }

        // Yeni Servis Formu (GET)
        public IActionResult Create()
        {
            try
            {
                var vm = new ServisViewModel
                {
                    Hastaneler = _hastaneService.GetAllHastaneler(),
                    Cihazlar = _cihazService.GetAllCihazlar()
                    .Select(c => new SelectListItem
                    {
                        Value = c.CihazId.ToString(),
                        Text = $"{(c.CihazAdi ?? "Cihaz")} - {(c.SeriNo ?? "SeriNo Yok")}"
                    }).ToList(),
                    CagriNedenleri = _cagriNedeniService.GetAll(),
                    ProblemAciklamalari = _problemAciklamaService.GetAll(),
                    Durumlar = _durumService.GetAll(),
                    Personeller = _kullaniciService.GetAllKullanicilar()
                };
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yeni servis formu hazırlanırken hata oluştu.");
                TempData["Error"] = "Form yüklenemedi.";
                return RedirectToAction("Index"); 
            }
        }

        // Yeni Servis Kaydı (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServisViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Hastaneler = _hastaneService.GetAllHastaneler();
                model.CagriNedenleri = _cagriNedeniService.GetAll();
                model.ProblemAciklamalari = _problemAciklamaService.GetAll();
                model.Durumlar = _durumService.GetAll();
                model.Personeller = _kullaniciService.GetAllKullanicilar();
                TempData["Error"] = "Lütfen tüm zorunlu alanları doldurun.";
                return View(model);
            }

            try
            {
                var servis = new Servis
                {
                    KurumId = model.KurumId,
                    CihazId = model.CihazId,
                    CagriNedeniId = model.CagriNedeniId,
                    ProblemAciklamaId = model.ProblemAciklamaId,
                    DurumId = model.DurumId,
                    KaydiYapanId = model.KaydiYapanId,
                    Detay = model.Detay,
                    YapilanIsler = model.YapilanIsler,
                    Aciklama = model.Aciklama,
                    DigerPersoneller = model.DigerPersoneller,
                    LabPersonelAdi = model.LabPersonelAdi,
                    CagriAlinmaTarih = model.CagriAlinmaTarih ?? DateTime.Now,
                    CalismaBaslangic = model.CalismaBaslangic,
                    CozumTarihi = model.CozumTarihi,
                    SeyahatDakika = model.SeyahatDakika,
                    CalismaDakika = model.CalismaDakika,
                    KapandiMi = false
                };

                _servisService.Add(servis);
                TempData["Success"] = "Yeni servis başarıyla kaydedildi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Servis kaydı sırasında hata oluştu.");
                TempData["Error"] = "Servis kaydedilemedi.";
                return View(model);
            }
        }


        // Servis Detayı
        public IActionResult Details(int id)
        {
            try
            {
                var servis = _servisService.GetById(id);
                if (servis == null)
                {
                    TempData["Error"] = "Servis bulunamadı.";
                    return RedirectToAction("Index");
                }

                var vm = new ServisViewModel
                {
                    Id = servis.Id,
                    KurumId = servis.KurumId,
                    CihazId = servis.CihazId,
                    Detay = servis.Detay,
                    Aciklama = servis.Aciklama,
                    YapilanIsler = servis.YapilanIsler,
                    Mudahaleler = servis.Mudahaleler?.ToList(),
                    ParcaHareketleri = new List<ParcaHareket>() // ileride ParcaController’dan gelecek
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Servis detayı yüklenirken hata oluştu. ServisId: {id}");
                TempData["Error"] = "Detay görüntülenemedi.";
                return RedirectToAction("Index");
            }
        }

        // Servis Kapatma
        [HttpPost]
        public IActionResult Close(int id, int kapatanId)
        {
            try
            {
                _servisService.CloseServis(id, kapatanId, DateTime.Now);
                TempData["Success"] = "Servis başarıyla kapatıldı.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Servis kapatma sırasında hata oluştu. ServisId: {id}");
                TempData["Error"] = "Servis kapatılamadı.";
            }

            return RedirectToAction("Index");
        }

        [HttpGet("GetCihazlarByHastane")]
        public IActionResult GetCihazlarByHastane(int hastaneId)
        {
            _logger.LogInformation($"GetCihazlarByHastane çağrıldı. hastaneId={hastaneId}");

            try
            {
                var cihazlar = _cihazService.GetAllCihazlar() 
                    .Where(c => c.HastaneId == hastaneId)
                    .Select(c => new
                    {
                        value = c.CihazId,
                        text = $"{c.CihazAdi ?? "Cihaz"} - {c.SeriNo ?? "Seri No Yok"}"
                    })
                    .ToList();

                return Json(cihazlar);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz listesi alınamadı!");
                return Json(new { success = false, message = ex.Message });
            }
        }



    }
}
