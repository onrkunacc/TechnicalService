using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.Filters;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class YardimciBirimServisController : Controller
    {
        private readonly IYardimciBirimServisService _servisService;
        private readonly IHastaneService _hastaneService;
        private readonly IYardimciBirimService _yardimciBirimService;
        private readonly IDurumService _durumService;
        private readonly ICagriNedeniService _cagriNedeniService;
        private readonly IKullaniciService _kullaniciService;
        private readonly ILogger<YardimciBirimServisController> _logger;

        public YardimciBirimServisController(
            IYardimciBirimServisService servisService,
            IHastaneService hastaneService,
            IYardimciBirimService yardimciBirimService,
            IDurumService durumService,
            ICagriNedeniService cagriNedeniService,
            IKullaniciService kullaniciService,
            ILogger<YardimciBirimServisController> logger)
        {
            _servisService = servisService;
            _hastaneService = hastaneService;
            _yardimciBirimService = yardimciBirimService;
            _durumService = durumService;
            _cagriNedeniService = cagriNedeniService;
            _kullaniciService = kullaniciService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var vm = new YardimciBirimServisListVm
            {
                Active = _servisService.GetActive().ToList(),
                Closed = _servisService.GetClosed().ToList()
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var s = _servisService.GetById(id);
                if (s == null) return NotFound();

                if (!CanEditOrClose(s))
                    return StatusCode(403, "Bu kaydı düzenleme yetkiniz yok.");

                var vm = BuildFormVm(new YardimciBirimServisFormVm
                {
                    Id = s.Id,
                    KurumId = s.KurumId,
                    YardimciBirimId = s.YardimciBirimId,
                    CagriNedeniId = s.CagriNedeniId,
                    DurumId = s.DurumId,
                    PersonelId = s.PersonelId,

                    Problem = s.Problem,
                    Detay = s.Detay,
                    Aciklama = s.Aciklama,
                    YapilanIsler = s.YapilanIsler,
                    LabPersonelAdi = s.LabPersonelAdi,

                    // ✅ saniyesiz göstermek için View’da asp-format kullanacağız
                    CagriAlinmaTarih = s.CagriAlinmaTarih
                });

                // Kurum seçiliyse: yardımcı birim dropdown'ını doldur
                if (vm.KurumId > 0)
                {
                    vm.YardimciBirimler = _yardimciBirimService.GetAllBirimler()
                        .Where(x => x.HastaneId == vm.KurumId)
                        .OrderBy(x => x.BirimAdi)
                        .Select(x => new SelectListItem($"{x.BirimAdi} ({x.Marka} {x.Model})", x.Id.ToString(), x.Id == vm.YardimciBirimId))
                        .ToList();
                }

                return PartialView("_EditYardimciBirimServisModal", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "YB Servis Edit(GET) hata. Id: {Id}", id);
                return StatusCode(500, "Form yüklenemedi.");
            }
        }

        // ✅ EDIT (POST) - Kaydı günceller
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(YardimciBirimServisFormVm model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Zorunlu alanları doldurun." });

            try
            {
                var s = _servisService.GetById(model.Id);
                if (s == null) return Json(new { success = false, message = "Servis bulunamadı." });

                if (!CanEditOrClose(s))
                    return Json(new { success = false, message = "Bu kaydı düzenleme yetkiniz yok." });

                // Güncelle
                s.KurumId = model.KurumId;
                s.YardimciBirimId = model.YardimciBirimId;
                s.CagriNedeniId = model.CagriNedeniId;
                s.DurumId = model.DurumId;
                s.PersonelId = model.PersonelId;

                s.Problem = string.IsNullOrWhiteSpace(model.Problem) ? null : model.Problem.Trim();
                s.Detay = model.Detay;
                s.Aciklama = model.Aciklama;
                s.YapilanIsler = model.YapilanIsler;
                s.LabPersonelAdi = model.LabPersonelAdi;

                s.CagriAlinmaTarih = model.CagriAlinmaTarih;

                s.DuzenlemeTarih = DateTime.Now;
                s.Islem = "Güncellendi";
                s.IslemTarih = DateTime.Now;

                _servisService.Update(s);

                return Json(new { success = true, message = "Servis güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "YB Servis Edit(POST) hata. Id: {Id}", model.Id);
                return Json(new { success = false, message = "Güncelleme başarısız." });
            }
        }

        [HttpGet]
        public IActionResult GetYardimciBirimlerByHastane([FromQuery] int hastaneId)
        {
            if (hastaneId <= 0) return Ok(Array.Empty<object>());

            var items = _yardimciBirimService.GetAllBirimler()
                .Where(x => x.HastaneId == hastaneId)
                .OrderBy(x => x.BirimAdi)
                .Select(x => new { value = x.Id, text = $"{x.BirimAdi} ({x.Marka} {x.Model})" })
                .ToList();

            return Ok(items);
        }

        [HttpGet]
        public IActionResult Create(int? kurumId = null)
        {
            var model = BuildFormVm(new YardimciBirimServisFormVm
            {
                KurumId = kurumId ?? 0,
                CagriAlinmaTarih = DateTime.Now
            });

            if (model.KurumId > 0)
            {
                model.YardimciBirimler = _yardimciBirimService.GetAllBirimler()
                    .Where(x => x.HastaneId == model.KurumId)
                    .OrderBy(x => x.BirimAdi)
                    .Select(x => new SelectListItem($"{x.BirimAdi} ({x.Marka} {x.Model})", x.Id.ToString()))
                    .ToList();
            }

            return PartialView("_CreateYardimciBirimServisModal", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(YardimciBirimServisFormVm model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Zorunlu alanları doldurun." });

            try
            {
                var sessionUserId = GetSessionUserId();
                var year = DateTime.Now.Year;
                var formNo = await _servisService.GenerateNextFormNoAsync(year, ct);

                var entity = new YardimciBirimServis
                {
                    KurumId = model.KurumId,
                    YardimciBirimId = model.YardimciBirimId,
                    CagriNedeniId = model.CagriNedeniId,
                    DurumId = model.DurumId,
                    PersonelId = model.PersonelId,
                    KaydiYapanId = sessionUserId > 0 ? sessionUserId : model.KaydiYapanId,
                    FormNo = formNo,
                    Problem = string.IsNullOrWhiteSpace(model.Problem) ? null : model.Problem.Trim(),
                    Detay = model.Detay,
                    Aciklama = model.Aciklama,
                    YapilanIsler = model.YapilanIsler,
                    LabPersonelAdi = model.LabPersonelAdi,
                    CagriAlinmaTarih = model.CagriAlinmaTarih ?? DateTime.Now,
                    KayitTarihi = DateTime.Now,
                    KapandiMi = false,
                    Islem = "Açıldı",
                    IslemTarih = DateTime.Now
                };

                _servisService.Add(entity);

                return Json(new { success = true, message = $"Servis oluşturuldu. Form No: {formNo}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "YB Servis Create hata");
                return Json(new { success = false, message = "Servis oluşturulamadı." });
            }
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                var s = _servisService.GetById(id);
                if (s == null) return NotFound();

                return PartialView("_YardimciBirimServisDetailsModal", s);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "YB Servis Details hata. Id: {Id}", id);
                return StatusCode(500, "Detay yüklenemedi.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult QuickClose(int id)
        {
            try
            {
                if (id <= 0) return Json(new { success = false, message = "Geçersiz id." });

                var servis = _servisService.GetById(id);
                if (servis == null) return Json(new { success = false, message = "Servis bulunamadı." });

                if (servis.KapandiMi)
                    return Json(new { success = false, message = "Servis zaten kapanmış." });

                var sessionUserId = GetSessionUserId();
                var rol = GetSessionRole();

                var isAdmin = string.Equals(rol, "admin", StringComparison.OrdinalIgnoreCase);
                var isOwner = servis.KaydiYapanId.HasValue && servis.KaydiYapanId.Value == sessionUserId;

                if (!isAdmin && !isOwner)
                    return Json(new { success = false, message = "Bu servisi kapatma yetkiniz yok. Sadece açan kişi veya admin kapatabilir." });

                _servisService.Close(id, sessionUserId, DateTime.Now);

                return Json(new { success = true, message = "Servis kapatıldı." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "YB Servis QuickClose hata. Id: {Id}", id);
                return Json(new { success = false, message = "Kapatma başarısız." });
            }
        }

        private YardimciBirimServisFormVm BuildFormVm(YardimciBirimServisFormVm vm)
        {
            vm.Hastaneler = _hastaneService.GetAllHastaneler()
                .Select(h => new SelectListItem(h.HastaneAdi, h.HastaneId.ToString(), h.HastaneId == vm.KurumId))
                .ToList();

            vm.YardimciBirimler = new List<SelectListItem>();

            vm.Durumlar = _durumService.GetAll()
                .Select(d => new SelectListItem(d.Ad, d.Id.ToString(), d.Id == vm.DurumId))
                .ToList();

            vm.CagriNedenleri = _cagriNedeniService.GetAll()
                .Select(x => new SelectListItem(x.Ad, x.Id.ToString(), x.Id == vm.CagriNedeniId))
                .ToList();

            vm.Personeller = _kullaniciService.GetAllKullanicilar()
                .Select(x => new SelectListItem($"{x.Isim} {x.Soyisim}", x.KullaniciId.ToString(), x.KullaniciId == vm.PersonelId))
                .ToList();

            return vm;
        }

        private bool CanEditOrClose(YardimciBirimServis servis)
        {
            var sessionUserId = GetSessionUserId();
            var rol = HttpContext.Session.GetString("Rol") ?? "";
            var isAdmin = string.Equals(rol, "admin", StringComparison.OrdinalIgnoreCase);
            var isOwner = servis.KaydiYapanId.HasValue && servis.KaydiYapanId.Value == sessionUserId;
            return isAdmin || isOwner;
        }

        private int GetSessionUserId()
        {
            // 1) Int32 olarak yazılmışsa (önerilen)
            var id = HttpContext.Session.GetInt32("UserId")
                     ?? HttpContext.Session.GetInt32("KullaniciId");

            if (id.HasValue && id.Value > 0)
                return id.Value;

            // 2) String olarak yazılmışsa (eski/karışık kullanım)
            var s = HttpContext.Session.GetString("UserId")
                    ?? HttpContext.Session.GetString("KullaniciId");

            if (!string.IsNullOrWhiteSpace(s) && int.TryParse(s, out var parsed) && parsed > 0)
                return parsed;

            return 0;
        }
        private string GetSessionRole()
        {
            return HttpContext.Session.GetString("Rol") ?? "";
        }
    }
}