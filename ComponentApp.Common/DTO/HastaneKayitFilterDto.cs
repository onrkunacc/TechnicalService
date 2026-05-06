

namespace ComponentApp.Common.DTO
{
    public class HastaneKayitFilterDto
    {
        public List<int>? HastaneIds { get; set; }   // çoklu hastane

        public string? KayitTuru { get; set; }
        public string? Durum { get; set; }
        public string? AramaMetni { get; set; }
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
    }
}
