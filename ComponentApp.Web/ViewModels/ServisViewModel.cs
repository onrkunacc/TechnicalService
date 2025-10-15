using ComponentApp.Data.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class ServisViewModel
    {
        public int Id { get; set; }

        // Form Alanları
        public int KurumId { get; set; }
        public int? CihazId { get; set; }
        public int? CagriNedeniId { get; set; }
        public int? ProblemAciklamaId { get; set; }
        public int? DurumId { get; set; }
        public int? KaydiYapanId { get; set; }
        public string? Detay { get; set; }
        public string? YapilanIsler { get; set; }
        public string? Aciklama { get; set; }
        public string? DigerPersoneller { get; set; }
        public string? LabPersonelAdi { get; set; }
        public DateTime? CagriAlinmaTarih { get; set; }
        public DateTime? CalismaBaslangic { get; set; }
        public DateTime? CozumTarihi { get; set; }
        public int? CalismaDakika { get; set; }
        public int? SeyahatDakika { get; set; }

        // DropDown Listeler
        public IEnumerable<Hastane> Hastaneler { get; set; } = new List<Hastane>();
        public IEnumerable<SelectListItem> Cihazlar { get; set; } = new List<SelectListItem>();
        public IEnumerable<CagriNedeni>? CagriNedenleri { get; set; }
        public IEnumerable<ProblemAciklama>? ProblemAciklamalari { get; set; }
        public IEnumerable<Durum>? Durumlar { get; set; }
        public IEnumerable<Kullanicilar>? Personeller { get; set; }

        // Alt ilişkiler
        public List<ServisMudahale>? Mudahaleler { get; set; }
        public List<ParcaHareket>? ParcaHareketleri { get; set; }
    }
}
