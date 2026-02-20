using ComponentApp.Data.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class ServisEditViewModel
    {
        public int Id { get; set; }
        public string? FormNo { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Kurum seçiniz.")]
        public int KurumId { get; set; }

        public int? CihazId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Çağrı nedeni seçiniz.")]
        public int? CagriNedeniId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Problem açıklaması seçiniz.")]
        public int? ProblemAciklamaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Durum seçiniz.")]
        public int? DurumId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Personel seçiniz.")]
        public int? PersonelId { get; set; }

        [Required(ErrorMessage = "Detay giriniz.")]
        [StringLength(1000, ErrorMessage = "Detay en fazla 1000 karakter olabilir.")]
        public string? Detay { get; set; }

        public string? YapilanIsler { get; set; }
        public string? Aciklama { get; set; }
        public string? LabPersonelAdi { get; set; }

        public DateTime? CagriAlinmaTarih { get; set; }
        public DateTime? CalismaBaslangic { get; set; }
        public DateTime? CozumTarihi { get; set; }
        public int? CalismaDakika { get; set; }
        public int? SeyahatDakika { get; set; }

        // Dropdown data (Edit modal için)
        public IEnumerable<Hastane> Hastaneler { get; set; } = new List<Hastane>();
        public IEnumerable<SelectListItem> Cihazlar { get; set; } = new List<SelectListItem>();
        public IEnumerable<CagriNedeni> CagriNedenleri { get; set; } = new List<CagriNedeni>();
        public IEnumerable<ProblemAciklama> ProblemAciklamalari { get; set; } = new List<ProblemAciklama>();
        public IEnumerable<Durum> Durumlar { get; set; } = new List<Durum>();
        public IEnumerable<Kullanicilar> Personeller { get; set; } = new List<Kullanicilar>();
    }

    // POST için 
    public class ServisEditPostModel
    {
        public int Id { get; set; }
        public int KurumId { get; set; }
        public int? CihazId { get; set; }
        public int? CagriNedeniId { get; set; }
        public int? ProblemAciklamaId { get; set; }
        public int? DurumId { get; set; }
        public int? PersonelId { get; set; }

        public string? Detay { get; set; }
        public string? YapilanIsler { get; set; }
        public string? Aciklama { get; set; }
        public string? LabPersonelAdi { get; set; }

        public DateTime? CagriAlinmaTarih { get; set; }
        public DateTime? CalismaBaslangic { get; set; }
        public DateTime? CozumTarihi { get; set; }
        public int? CalismaDakika { get; set; }
        public int? SeyahatDakika { get; set; }
    }
}