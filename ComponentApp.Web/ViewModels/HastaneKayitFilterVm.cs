using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.ViewModels
{
    public class HastaneKayitFilterVm
    {
        public int? HastaneId { get; set; }
        public string? KayitTuru { get; set; }
        public string? Durum { get; set; }
        public string? AramaMetni { get; set; }
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }

        public List<SelectListItem> Hastaneler { get; set; } = new();
        public List<SelectListItem> KayitTurleri { get; set; } = new();
        public List<SelectListItem> Durumlar { get; set; } = new();

        public int ToplamKayit { get; set; }
        public int ToplamHastane { get; set; }
        public int ToplamYardimciBirim { get; set; }
        public int ToplamCihaz { get; set; }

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