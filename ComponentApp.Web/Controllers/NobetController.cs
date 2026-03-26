using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class NobetController : Controller
    {
        private readonly INobetService _nobetService;
        private readonly IKullaniciService _kullaniciService;

        public NobetController(INobetService nobetService, IKullaniciService kullaniciService)
        {
            _nobetService = nobetService;
            _kullaniciService = kullaniciService;
        }

        // ── GET /Nobet/Today ────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Today()
        {
            var list = await _nobetService.GetTodayAsync();
            return Json(list.Select(MapToDto));
        }

        // ── GET /Nobet/Week?date=2026-03-25 ────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Week([FromQuery] DateTime? date)
        {
            var list = await _nobetService.GetWeekAsync(date ?? DateTime.Today);
            return Json(list.Select(MapToDto));
        }

        // ── GET /Nobet/Kullanicilar — dropdown için ─────────────────────────
        [HttpGet]
        public IActionResult Kullanicilar()
        {
            var list = _kullaniciService.GetAllKullanicilar()
                .Select(k => new
                {
                    value = k.KullaniciId,
                    text = $"{k.Isim} {k.Soyisim}"
                })
                .OrderBy(x => x.text)
                .ToList();
            return Json(list);
        }

        // ── POST /Nobet/Upsert ──────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert([FromBody] NobetUpsertDto dto)
        {
            if (dto == null || dto.KullaniciId <= 0 || dto.Tarih == default)
                return BadRequest(new { success = false, message = "Geçersiz veri." });

            try
            {
                var entity = await _nobetService.UpsertAsync(dto.KullaniciId, dto.Tarih, dto.Not);
                return Json(new { success = true, id = entity.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ── POST /Nobet/Delete ──────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            if (id <= 0) return BadRequest(new { success = false });
            await _nobetService.DeleteAsync(id);
            return Json(new { success = true });
        }

        // ── Helpers ─────────────────────────────────────────────────────────
        private static object MapToDto(ComponentApp.Data.Models.NobetTakvimi x) => new
        {
            id = x.Id,
            kullaniciId = x.KullaniciId,
            ad = x.Kullanici != null ? $"{x.Kullanici.Isim} {x.Kullanici.Soyisim}" : "-",
            tarih = x.Tarih.ToString("yyyy-MM-dd"),
            tarihTr = x.Tarih.ToString("dd.MM.yyyy"),
            gunAdi = x.Tarih.ToString("dddd", new System.Globalization.CultureInfo("tr-TR")),
            not = x.Not ?? ""
        };
    }

    public class NobetUpsertDto
    {
        public int KullaniciId { get; set; }
        public DateTime Tarih { get; set; }
        public string? Not { get; set; }
    }
}
