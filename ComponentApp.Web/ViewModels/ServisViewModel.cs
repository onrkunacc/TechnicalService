using ComponentApp.Data.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class ServisViewModel
    {
        public int Id { get; set; }

        // 🔹 Liste/detay için
        public string? FormNo { get; set; }
        public DateTime? KayitTarihi { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Kurum seçiniz.")]
        public int KurumId { get; set; }
        public int? CihazId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Çağrı nedeni seçiniz.")]
        public int? CagriNedeniId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Problem açıklaması seçiniz.")]
        public int? ProblemAciklamaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Durum seçiniz.")]
        public int? DurumId { get; set; }
        public int? KaydiYapanId { get; set; }
        [Required(ErrorMessage = "Detay giriniz.")]
        [StringLength(1000, ErrorMessage = "Detay en fazla 1000 karakter olabilir.")]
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
        public int? PersonelId { get; set; }   // ✅ dropdown

        // 🔹 Gösterim adları
        public string? KurumAdi { get; set; }
        public string? CihazAdi { get; set; }
        public string? DurumAdi { get; set; }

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
        public IEnumerable<Parca> Parcalar { get; set; } = Enumerable.Empty<Parca>();

        // Yedek parça modal → POST gizli alanı
        public string? YedekParcalarJson { get; set; }

      

        // ── YENİ: Gösterim için ek alanlar ────────────────────────────────
        public string? KaydiYapanAdi { get; set; }
        public string? KapatanAdi { get; set; }
        public string? PersonelAdi { get; set; }
        public string? CagriNedeniAdi { get; set; }
        public string? ProblemAciklamaAdi { get; set; }
        public string? CihazSeriNo { get; set; }

        public DateTime? KapanmaTarih { get; set; }
        public DateTime? AcmaTarihi { get; set; }
        public bool KapandiMi { get; set; }

        public int? SeyahatSaat { get; set; }
        public int? CalismaSaat { get; set; }

        public string? YedekParcalarText { get; set; }   // Servis.YedekParcalar (legacy serbest metin)
    }
}
