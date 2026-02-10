using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class YardimciBirimServisFormVm
    {
        public int Id { get; set; }

        [Required]
        public int KurumId { get; set; }

        [Required]
        public int YardimciBirimId { get; set; }

        public int? CagriNedeniId { get; set; }
        public int? DurumId { get; set; }
        public int? PersonelId { get; set; }

        public int? KaydiYapanId { get; set; }

        public string? FormNo { get; set; }

        // ✅ Manuel problem
        [StringLength(500)]
        public string? Problem { get; set; }

        public string? Detay { get; set; }
        public string? Aciklama { get; set; }
        public string? YapilanIsler { get; set; }
        public string? LabPersonelAdi { get; set; }
        public DateTime? CagriAlinmaTarih { get; set; }

        public List<SelectListItem> Hastaneler { get; set; } = new();
        public List<SelectListItem> YardimciBirimler { get; set; } = new(); // ✅ Kurum seçimine göre ajax dolacak
        public List<SelectListItem> CagriNedenleri { get; set; } = new();
        public List<SelectListItem> Durumlar { get; set; } = new();
        public List<SelectListItem> Personeller { get; set; } = new();
    }
}
