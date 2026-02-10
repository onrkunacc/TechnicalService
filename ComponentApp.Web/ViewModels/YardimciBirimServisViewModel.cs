using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class YardimciBirimServisViewModel
    {
        public int Id { get; set; }

        [Required]
        public int KurumId { get; set; }

        [Required]
        public int YardimciBirimId { get; set; }

        public int? CagriNedeniId { get; set; }
        public int? ProblemAciklamaId { get; set; }
        public int? DurumId { get; set; }

        public int? PersonelId { get; set; }
        public int? KaydiYapanId { get; set; }

        public string? FormNo { get; set; }
        public string? Detay { get; set; }
        public string? Aciklama { get; set; }
        public string? YapilanIsler { get; set; }
        public string? LabPersonelAdi { get; set; }

        public DateTime? CagriAlinmaTarih { get; set; }
        public DateTime? AcmaTarihi { get; set; }
        public DateTime? CozumTarihi { get; set; }
        public DateTime? KapanmaTarih { get; set; }
        public DateTime? KayitTarihi { get; set; }

        public bool KapandiMi { get; set; }

        // Display
        public string? KurumAdi { get; set; }
        public string? YardimciBirimAdi { get; set; }
        public string? DurumAdi { get; set; }

        // Selects
        public IEnumerable<SelectListItem> Hastaneler { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> YardimciBirimler { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> CagriNedenleri { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> ProblemAciklamalari { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> Durumlar { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> Personeller { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
