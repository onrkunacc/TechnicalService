using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class YardimciBirimHareketController : Controller
    {
        private readonly IYardimciBirimHareketService _hareketService;
        private readonly IHastaneService _hastaneService;
        private readonly IKullaniciService _kullaniciService;

        public YardimciBirimHareketController(
            IYardimciBirimHareketService hareketService,
            IHastaneService hastaneService,
            IKullaniciService kullaniciService)
        {
            _hareketService = hareketService;
            _hastaneService = hastaneService;
            _kullaniciService = kullaniciService;
        }

        // GET /YardimciBirimHareket/List?yardimciBirimId=5
        [HttpGet]
        public async Task<IActionResult> List(int yardimciBirimId)
        {
            var list = await _hareketService.GetByYardimciBirimAsync(yardimciBirimId);
            var result = list.Select(h => new
            {
                id = h.Id,
                tip = (int)h.Tip,
                tipAdi = h.Tip == YBHareketTipi.KonumDegisikligi ? "Konum Değişikliği" : "Bakım / Servis",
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

        // GET /YardimciBirimHareket/FormData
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

        // POST /YardimciBirimHareket/Add
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromBody] YBHareketDto dto)
        {
            if (dto == null || dto.YardimciBirimId <= 0)
                return BadRequest(new { success = false, message = "Geçersiz veri." });

            try
            {
                var hareket = new YardimciBirimHareket
                {
                    YardimciBirimId = dto.YardimciBirimId,
                    Tip = (YBHareketTipi)dto.Tip,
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
                return Json(new { success = true, message = "Hareket kaydedildi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // GET /YardimciBirimHareket/ListAll?hastaneIds=1&hastaneIds=2&baslangic=2024-01-01&bitis=2024-12-31
        [HttpGet]
        public async Task<IActionResult> ListAll(
            [FromQuery] int[]? hastaneIds = null,
            [FromQuery] DateTime? baslangic = null,
            [FromQuery] DateTime? bitis = null)
        {
            var list = await _hareketService.GetAllAsync(hastaneIds, baslangic, bitis);
            var result = list.Select(h => new
            {
                id = h.Id,
                varlikTur = "Yardımcı Birim",
                varlikAdi = h.YardimciBirim?.BirimAdi ?? "—",
                tip = (int)h.Tip,
                tipAdi = h.Tip == YBHareketTipi.KonumDegisikligi ? "Konum Değişikliği" : "Bakım / Servis",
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

        // POST /YardimciBirimHareket/Delete
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            if (id <= 0) return BadRequest(new { success = false });
            await _hareketService.DeleteAsync(id);
            return Json(new { success = true });
        }
    }

    public class YBHareketDto
    {
        public int YardimciBirimId { get; set; }
        public int Tip { get; set; }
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
