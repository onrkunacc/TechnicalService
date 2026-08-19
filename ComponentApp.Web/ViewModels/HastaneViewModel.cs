using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class HastaneViewModel
    {
        public int HastaneId { get; set; }

        [Required(ErrorMessage = "Hastane adı zorunludur")]
        public string HastaneAdi { get; set; }

        public string? Yetkili { get; set; }

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        public string? Telefon { get; set; }
        public double? Enlem { get; set; }
        public double? Boylam { get; set; }
    }
}
