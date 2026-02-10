using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class DashboardController : Controller
    {
        private readonly IServisService _servisService;
        private readonly IParcaService _parcaService;
        private readonly IYardimciBirimService _yardimciBirimService;
        private readonly IIsTakvimService _isTakvimService;
        private readonly IKullaniciService _kullaniciService;

        public DashboardController(
            IServisService servisService,
            IParcaService parcaService,
            IYardimciBirimService yardimciBirimService,
            IIsTakvimService isTakvimService,
            IKullaniciService kullaniciService)
        {
            _servisService = servisService;
            _parcaService = parcaService;
            _yardimciBirimService = yardimciBirimService;
            _isTakvimService = isTakvimService;
            _kullaniciService = kullaniciService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var kullanicilar = _kullaniciService.GetAllKullanicilar()
                .Select(k => new SelectListItem
                {
                    Value = k.KullaniciId.ToString(),
                    Text = $"{k.Isim} {k.Soyisim}"
                })
                .ToList();

            var vm = new DashboardViewModel
            {
                ServisSayisi = _servisService.GetAll().Count(),
                ParcaSayisi = _parcaService.GetAllParcalar().Count(),
                DevamEdenServisSayisi = _servisService.GetActive().Count(), 

                YardimciBirimSayisi = _yardimciBirimService.GetAllBirimler().Count(),
                Kullanicilar = kullanicilar,
                Events = new List<CalendarEventVm>() // ajax ile gelecek
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetCalendarEvents(DateTime start, DateTime end)
        {
            var list = await _isTakvimService.GetRangeAsync(start, end);

            var res = list.Select(x => new
            {
                id = x.Id,
                title = x.Baslik,
                start = x.Baslangic,
                end = x.Bitis,
                allDay = false,
                extendedProps = new
                {
                    aciklama = x.Aciklama,
                    sonTarih = x.SonTarih,
                    tamamlandi = x.TamamlandiMi,

                    // JS tarafı bununla set edecek
                    olusturanKullaniciId = x.OlusturanKullaniciId,

                    olusturanAd = x.OlusturanKullanici != null
                        ? $"{x.OlusturanKullanici.Isim} {x.OlusturanKullanici.Soyisim}"
                        : ""
                }
            });

            return Json(res);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCalendarEvent([FromBody] CalendarTaskDto dto)
        {
            if (dto == null) return BadRequest("Boş istek.");
            if (!ModelState.IsValid) return BadRequest("Zorunlu alanlar eksik.");
            if (!dto.Baslangic.HasValue) return BadRequest("Başlangıç zorunlu.");
            if (!dto.OlusturanKullaniciId.HasValue || dto.OlusturanKullaniciId.Value <= 0)
                return BadRequest("Oluşturan kullanıcı zorunlu.");

            var e = new IsTakvimGorev
            {
                Baslik = dto.Baslik.Trim(),
                Aciklama = dto.Aciklama,
                Baslangic = dto.Baslangic.Value,
                Bitis = dto.Bitis,
                SonTarih = dto.SonTarih,
                TamamlandiMi = dto.TamamlandiMi,
                OlusturanKullaniciId = dto.OlusturanKullaniciId.Value,
                OlusturmaTarihi = DateTime.Now
            };

            var id = await _isTakvimService.CreateAsync(e);
            return Json(new { success = true, id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCalendarEvent([FromBody] CalendarTaskDto dto)
        {
            if (dto == null) return BadRequest("Boş istek.");
            if (!dto.Id.HasValue || dto.Id.Value <= 0) return BadRequest("Id zorunlu.");
            if (!ModelState.IsValid) return BadRequest("Zorunlu alanlar eksik.");
            if (!dto.OlusturanKullaniciId.HasValue || dto.OlusturanKullaniciId.Value <= 0)
                return BadRequest("Oluşturan kullanıcı zorunlu.");
            if (!dto.Baslangic.HasValue) return BadRequest("Başlangıç zorunlu.");

            var e = await _isTakvimService.GetByIdAsync(dto.Id.Value);
            if (e == null) return NotFound();

            e.Baslik = dto.Baslik.Trim();
            e.Aciklama = dto.Aciklama;
            e.Baslangic = dto.Baslangic.Value;
            e.Bitis = dto.Bitis;
            e.SonTarih = dto.SonTarih;
            e.TamamlandiMi = dto.TamamlandiMi;
            e.OlusturanKullaniciId = dto.OlusturanKullaniciId.Value;

            await _isTakvimService.UpdateAsync(e);
            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCalendarEvent([FromBody] int id)
        {
            if (id <= 0) return BadRequest("Id geçersiz.");
            await _isTakvimService.DeleteAsync(id);
            return Json(new { success = true });
        }
    }
}
