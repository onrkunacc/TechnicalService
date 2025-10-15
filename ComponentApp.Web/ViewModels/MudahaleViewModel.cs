using ComponentApp.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class MudahaleViewModel
    {
        public int Id { get; set; }

        [Required]
        public int ServisId { get; set; }

        [Required(ErrorMessage = "Personel seçimi zorunludur.")]
        public int PersonelId { get; set; }

        [Display(Name = "Müdahale Edenler")]
        public string? MudahaleEdenler { get; set; }

        [Display(Name = "Müdahale Tipi")]
        public int? TipId { get; set; }

        [Required(ErrorMessage = "Başlangıç tarihi zorunludur.")]
        public DateTime Baslangic { get; set; }

        public DateTime? Bitis { get; set; }

        // Dropdown verileri
        public IEnumerable<MudahaleTipi>? MudahaleTipleri { get; set; }
        public IEnumerable<Kullanicilar>? Personeller { get; set; }
    }
}
