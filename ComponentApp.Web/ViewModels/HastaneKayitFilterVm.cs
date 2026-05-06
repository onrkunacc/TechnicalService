// ComponentApp.Web/ViewModels/HastaneKayitFilterVm.cs
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.ViewModels
{
    public class HastaneKayitFilterVm
    {
        // ── Filtre alanları ──────────────────────────────────────────────
        public List<int>? HastaneIds { get; set; }          // çoklu hastane
        public string? KayitTuru { get; set; }
        public string? Durum { get; set; }
        public string? AramaMetni { get; set; }
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }

        // ── Dropdown listeleri ───────────────────────────────────────────
        public List<SelectListItem> Hastaneler { get; set; } = new();
        public List<SelectListItem> KayitTurleri { get; set; } = new();
        public List<SelectListItem> Durumlar { get; set; } = new();

        // ── KPI sayaçları ────────────────────────────────────────────────
        public int ToplamKayit { get; set; }
        public int ToplamHastane { get; set; }
        public int ToplamYardimciBirim { get; set; }
        public int ToplamCihaz { get; set; }

        // ── Sonuç satırları ──────────────────────────────────────────────
        public List<HastaneKayitRowVm> Rows { get; set; } = new();
    }

    public class HastaneKayitRowVm
    {
        public int Id { get; set; }
        public string KayitTuru { get; set; } = "";
        public int? HastaneId { get; set; }
        public string HastaneAdi { get; set; } = "";
        public string Adi { get; set; } = "";
        public string? Marka { get; set; }
        public string? Model { get; set; }
        public string? SeriNo { get; set; }
        public string? Durum { get; set; }
        public string? Konum { get; set; }
        public DateTime? Tarih { get; set; }
        public DateTime? SonBakimTarihi { get; set; }
        public string? Notlar { get; set; }
    }
}
