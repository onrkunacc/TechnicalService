using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComponentApp.Data.Models
{
    public class Istek
    {
        [Key]
        public int IstekId { get; set; }

        [Required]
        public int ParcaId { get; set; } // Foreign Key - Parçalar tablosu ile ilişki
        [ForeignKey("ParcaId")]
        public Parca Parca { get; set; } // Navigation property

        [Required]
        public int IsteyenKullaniciId { get; set; } // Foreign Key - Kullanicilar tablosu ile ilişki
        [ForeignKey("IsteyenKullaniciId")]
        public Kullanicilar IsteyenKullanici { get; set; } // Navigation property

        [Required]
        public int HastaneId { get; set; } // Foreign Key - Hastaneler tablosu ile ilişki
        [ForeignKey("HastaneId")]
        public Hastane Hastane { get; set; } // Navigation property

        [Required]
        public int Adet { get; set; } // İstenen parça adeti

        public string? CmsTicketNo { get; set; } // Nullable - CMS ticket numarası

        public string? FseStok { get; set; } // Nullable - FSE stok bilgisi

        [Required]
        public decimal Cost { get; set; } // Zorunlu - Parça maliyeti

        [Required]
        public bool GeldiMi { get; set; } // Zorunlu - Parça geldi mi?

        public DateTime? TarihSaat { get; set; } // Nullable - Parça geldiği tarih

        public string? KargoAdi { get; set; } // Nullable - Kargo adı

        public int? GeldiKullaniciId { get; set; } // Nullable - Parçayı teslim alan kullanıcı ID
        [ForeignKey("GeldiKullaniciId")]
        public Kullanicilar? GeldiKullanici { get; set; } // Nullable - Navigation property

        [Required]
        public int AksiyonId { get; set; } // Foreign Key - Aksiyonlar tablosu ile ilişki
        [ForeignKey("AksiyonId")]
        public Aksiyon Aksiyon { get; set; } // Navigation property

        public string? Aciklama { get; set; } // Nullable - Açıklama

        [Required]
        public int CihazId { get; set; } // Foreign Key - Cihazlar tablosu ile ilişki
        public Cihaz Cihaz { get; set; } // Navigation property
        public int? FseKullaniciId { get; set; }  

        [ForeignKey(nameof(FseKullaniciId))]
        public FseKullanici? FseKullanici { get; set; }

        public ParcaDurumu ParcaDurumu { get; set; } = ParcaDurumu.OnayBekliyor;

        public bool GecikmeBildirimGonderildi { get; set; } = false;
    }
}
