using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class CihazHareketController : Controller
    {
        private readonly ICihazHareketService _hareketService;
        private readonly IHastaneService _hastaneService;
        private readonly IKullaniciService _kullaniciService;
        private readonly ComponentAppDbContext _context;
        public CihazHareketController(
            ICihazHareketService hareketService,
            IHastaneService hastaneService,
            IKullaniciService kullaniciService,
            ComponentAppDbContext context)
        {
            _hareketService = hareketService;
            _hastaneService = hastaneService;
            _kullaniciService = kullaniciService;
            _context = context;
        }

        // GET /CihazHareket/List?cihazId=5
        [HttpGet]
        public async Task<IActionResult> List(int cihazId)
        {
            var list = await _hareketService.GetByCihazAsync(cihazId);
            var result = list.Select(h => new
            {
                id = h.Id,
                tip = (int)h.Tip,
                tipAdi = h.Tip == HareketTipi.KonumDegisikligi ? "Konum Değişikliği" : "Bakım / Servis",
                eskiHastane = h.EskiHastane?.HastaneAdi ?? "-",
                yeniHastane = h.YeniHastane?.HastaneAdi ?? "-",
                eskiKonum = h.EskiKonum ?? "-",
                yeniKonum = h.YeniKonum ?? "-",
                bakimAciklama = h.BakimAciklama ?? "-",
                bakimTarihi = h.BakimTarihi?.ToString("dd.MM.yyyy"),
                not = h.Not ?? "",
                kaydeden = h.KaydedenKullanici != null
                    ? $"{h.KaydedenKullanici.Isim} {h.KaydedenKullanici.Soyisim}"
                    : "-",
                kayitTarihi = h.KayitTarihi.ToString("dd.MM.yyyy HH:mm")
            });
            return Json(result);
        }

        // GET /CihazHareket/FormData — dropdown verileri
        [HttpGet]
        public IActionResult FormData()
        {
            var hastaneler = _hastaneService.GetAllHastaneler()
                .OrderBy(h => h.HastaneAdi)
                .Select(h => new { value = h.HastaneId, text = h.HastaneAdi })
                .ToList();

            var kullanicilar = _kullaniciService.GetAllKullanicilar()
                .OrderBy(k => k.Isim)
                .Select(k => new { value = k.KullaniciId, text = $"{k.Isim} {k.Soyisim}" })
                .ToList();

            return Json(new { hastaneler, kullanicilar });
        }

        // CihazHareketController.cs — Add action güncellendi
        // Transfer olduğunda Cihaz.HastaneId ve City otomatik güncelleniyor

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromBody] CihazHareketDto dto)
        {
            if (dto == null || dto.CihazId <= 0)
                return BadRequest(new { success = false, message = "Geçersiz veri." });

            try
            {
                var hareket = new CihazHareket
                {
                    CihazId = dto.CihazId,
                    Tip = (HareketTipi)dto.Tip,
                    EskiHastaneId = dto.EskiHastaneId,
                    YeniHastaneId = dto.YeniHastaneId,
                    EskiKonum = dto.EskiKonum,
                    YeniKonum = dto.YeniKonum,
                    BakimAciklama = dto.BakimAciklama,
                    BakimTarihi = dto.BakimTarihi,
                    Not = dto.Not,
                    KaydedenKullaniciId = dto.KaydedenKullaniciId
                };

                await _hareketService.AddAsync(hareket);

                // ── YENİ: Konum değişikliğinde cihazı direkt taşı ────────────────
                if (dto.Tip == 1 && dto.YeniHastaneId.HasValue) // KonumDegisikligi
                {
                    var cihaz = await _context.Cihazlar.FindAsync(dto.CihazId);
                    if (cihaz != null)
                    {
                        cihaz.HastaneId = dto.YeniHastaneId.Value;
                        cihaz.Konum = dto.YeniKonum ?? cihaz.Konum;
                        cihaz.GuncellemeTarihi = DateTime.Now;
                        cihaz.AktifIslem = "Transfer yapıldı";

                        await _context.SaveChangesAsync();
                    }
                }
                // ─────────────────────────────────────────────────────────────────

                return Json(new { success = true, message = "Hareket kaydedildi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // POST /CihazHareket/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            if (id <= 0) return BadRequest(new { success = false });
            await _hareketService.DeleteAsync(id);
            return Json(new { success = true });
        }
       
        [HttpGet]
        public async Task<IActionResult> ListAll(
            [FromQuery] int[]? hastaneIds = null,
            [FromQuery] DateTime? baslangic = null,
            [FromQuery] DateTime? bitis = null)
        {
            var q = _context.CihazHareketleri
                .AsNoTracking()
                .Include(h => h.Cihaz)
                .Include(h => h.EskiHastane)
                .Include(h => h.YeniHastane)
                .Include(h => h.KaydedenKullanici)
                .AsQueryable();

            if (hastaneIds?.Length > 0)
                q = q.Where(h =>
                    (h.EskiHastaneId.HasValue && hastaneIds.Contains(h.EskiHastaneId.Value)) ||
                    (h.YeniHastaneId.HasValue && hastaneIds.Contains(h.YeniHastaneId.Value)));

            if (baslangic.HasValue)
                q = q.Where(h => h.KayitTarihi >= baslangic.Value);

            if (bitis.HasValue)
                q = q.Where(h => h.KayitTarihi <= bitis.Value.AddDays(1));

            var list = await q.OrderByDescending(h => h.KayitTarihi).ToListAsync();

            var result = list.Select(h => new
            {
                id = h.Id,
                varlikTur = "Cihaz",
                varlikAdi = h.Cihaz?.CihazAdi ?? "—",
                tip = (int)h.Tip,
                tipAdi = h.Tip == HareketTipi.KonumDegisikligi ? "Konum Değişikliği" : "Bakım / Servis",
                eskiHastane = h.EskiHastane?.HastaneAdi ?? "-",
                yeniHastane = h.YeniHastane?.HastaneAdi ?? "-",
                eskiKonum = h.EskiKonum ?? "-",
                yeniKonum = h.YeniKonum ?? "-",
                bakimAciklama = h.BakimAciklama ?? "-",
                bakimTarihi = h.BakimTarihi?.ToString("dd.MM.yyyy"),
                not = h.Not ?? "",
                kaydeden = h.KaydedenKullanici != null
                                ? $"{h.KaydedenKullanici.Isim} {h.KaydedenKullanici.Soyisim}" : "-",
                kayitTarihi = h.KayitTarihi.ToString("dd.MM.yyyy HH:mm")
            });

            return Json(result);
        }

    }

    public class CihazHareketDto
    {
        public int CihazId { get; set; }
        public int Tip { get; set; }   // 1=Konum, 2=Bakim
        public int? EskiHastaneId { get; set; }
        public int? YeniHastaneId { get; set; }
        public string? EskiKonum { get; set; }
        public string? YeniKonum { get; set; }
        public string? BakimAciklama { get; set; }
        public DateTime? BakimTarihi { get; set; }
        public string? Not { get; set; }
        public int? KaydedenKullaniciId { get; set; }
    }
}
