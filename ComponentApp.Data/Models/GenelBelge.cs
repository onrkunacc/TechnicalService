using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComponentApp.Data.Models
{
    public class GenelBelge
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(250)]
        public string BelgeAdi { get; set; } = "";

        [Required, StringLength(300)]
        public string DosyaAdi { get; set; } = "";      // Diskteki fiziksel dosya adı (guid)

        [Required, StringLength(250)]
        public string OrijinalAd { get; set; } = "";     // Kullanıcının yüklediği orijinal ad

        [StringLength(20)]
        public string Uzanti { get; set; } = "";

        public long BoyutBytes { get; set; }

        [ForeignKey("YukleyenKullanici")]
        public int? YukleyenKullaniciId { get; set; }
        public Kullanicilar? YukleyenKullanici { get; set; }

        public DateTime YuklemeTarihi { get; set; } = DateTime.Now;

        /// <summary>Null ise süresiz — hiç silinmez.</summary>
        public DateTime? SilinmeTarihi { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; }
    }

    /// <summary>Her kullanıcının Genel Belgeler panelini son görüntüleme zamanı — bildirim sayacı için.</summary>
    public class GenelBelgeOkuma
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Kullanici")]
        public int KullaniciId { get; set; }
        public Kullanicilar? Kullanici { get; set; }

        public DateTime SonGorulmeTarihi { get; set; } = DateTime.Now;
    }
}