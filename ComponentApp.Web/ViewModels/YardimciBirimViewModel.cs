using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class YardimciBirimViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Birim adı zorunludur.")]
        [Display(Name = "Birim Adı")]
        public string BirimAdi { get; set; }

        [Display(Name = "Marka")]
        public string? Marka { get; set; }

        [Display(Name = "Model")]
        public string? Model { get; set; }

        [Display(Name = "Seri No")]
        public string? SeriNo { get; set; }

        [Required(ErrorMessage = "Hastane seçimi zorunludur.")]
        [Display(Name = "Bağlı Hastane")]
        public int HastaneId { get; set; }

        public string? HastaneAdi { get; set; }

        [Display(Name = "Durum")]
        public string? Durum { get; set; } // Aktif / Arızalı / Serviste

        [Display(Name = "Konum / Birim")]
        public string? Konum { get; set; }

        [Display(Name = "Kurulum Tarihi")]
        public DateTime? KurulumTarihi { get; set; }

        [Display(Name = "Son Bakım Tarihi")]
        public DateTime? SonBakimTarihi { get; set; }

        [Display(Name = "Notlar")]
        public string? Notlar { get; set; }

        // Dropdown verisi
        public List<SelectListItem>? Hastaneler { get; set; } = new();
    }
}
