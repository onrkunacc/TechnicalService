using ComponentApp.Common.DTO;
using ComponentApp.Services.Interfaces;

namespace ComponentApp.Services.Services
{
    public class HastaneKayitService : IHastaneKayitService
    {
        private readonly IHastaneService _hastaneService;
        private readonly ICihazService _cihazService;
        private readonly IYardimciBirimService _yardimciBirimService;

        public HastaneKayitService(
            IHastaneService hastaneService,
            ICihazService cihazService,
            IYardimciBirimService yardimciBirimService)
        {
            _hastaneService = hastaneService;
            _cihazService = cihazService;
            _yardimciBirimService = yardimciBirimService;
        }

        public async Task<List<HastaneKayitRowDto>> GetRowsAsync(HastaneKayitFilterDto filter, CancellationToken ct)
        {
            var result = new List<HastaneKayitRowDto>();


            // ─────────────────────────────
            // 2. CİHAZLAR
            // ─────────────────────────────
            if (IsIncluded(filter.KayitTuru, "Cihaz"))
            {
                var cihazlar = await _cihazService.GetCihazIndexRowsAsync(ct);

                result.AddRange(cihazlar.Select(c => new HastaneKayitRowDto
                {
                    Id = c.CihazId,
                    KayitTuru = "Cihaz",
                    HastaneId = c.HastaneId,
                    HastaneAdi = c.HastaneAdi ?? "Bilinmiyor",
                    Adi = c.CihazAdi,
                    Model = c.ModuleType,
                    SeriNo = c.SeriNo,
                    Durum = c.Durum,
                    Konum = c.Konum,
                    Tarih = c.InstallDate,
                    SonBakimTarihi = c.LastServiceDate,
                    Notlar = c.City
                }));
            }

            // ─────────────────────────────
            // 3. YARDIMCI BİRİMLER
            // ─────────────────────────────
            if (IsIncluded(filter.KayitTuru, "YardimciBirim"))
            {
                var birimler = _yardimciBirimService.GetAllBirimler();

                result.AddRange(birimler.Select(b => new HastaneKayitRowDto
                {
                    Id = b.Id,
                    KayitTuru = "Yardımcı Birim",
                    HastaneId = b.HastaneId,
                    HastaneAdi = b.Hastane?.HastaneAdi ?? "Bilinmiyor",
                    Adi = b.BirimAdi,
                    Marka = b.Marka,
                    Model = b.Model,
                    SeriNo = b.SeriNo,
                    Durum = b.Durum,
                    Konum = b.Konum,
                    Tarih = b.KurulumTarihi,
                    SonBakimTarihi = b.SonBakimTarihi,
                    Notlar = b.Notlar
                }));
            }

            // ─────────────────────────────
            // 4. FİLTRELER
            // ─────────────────────────────

            if (filter.HastaneId.HasValue)
            {
                result = result
                    .Where(x => x.HastaneId == filter.HastaneId.Value)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(filter.Durum))
            {
                result = result
                    .Where(x => (x.Durum ?? "").Equals(filter.Durum, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (filter.BaslangicTarihi.HasValue)
            {
                result = result
                    .Where(x => x.Tarih.HasValue &&
                                x.Tarih.Value.Date >= filter.BaslangicTarihi.Value.Date)
                    .ToList();
            }

            if (filter.BitisTarihi.HasValue)
            {
                result = result
                    .Where(x => x.Tarih.HasValue &&
                                x.Tarih.Value.Date <= filter.BitisTarihi.Value.Date)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(filter.AramaMetni))
            {
                var term = filter.AramaMetni.Trim().ToLower();

                result = result.Where(x =>
                    (x.HastaneAdi ?? "").ToLower().Contains(term) ||
                    (x.Adi ?? "").ToLower().Contains(term) ||
                    (x.Marka ?? "").ToLower().Contains(term) ||
                    (x.Model ?? "").ToLower().Contains(term) ||
                    (x.SeriNo ?? "").ToLower().Contains(term) ||
                    (x.Konum ?? "").ToLower().Contains(term) ||
                    (x.Notlar ?? "").ToLower().Contains(term)
                ).ToList();
            }

            // ─────────────────────────────
            // 5. ORDER
            // ─────────────────────────────
            return result
                .OrderBy(x => x.HastaneAdi)
                .ThenBy(x => x.KayitTuru)
                .ThenBy(x => x.Adi)
                .ToList();
        }

        // ─────────────────────────────
        // HELPER
        // ─────────────────────────────
        private static bool IsIncluded(string? filterValue, string type)
        {
            return string.IsNullOrWhiteSpace(filterValue)
                   || filterValue == "Tum"
                   || filterValue == type;
        }
    }
}