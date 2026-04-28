// ComponentApp.Data/Models/CihazBelge.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComponentApp.Data.Models
{
    public class CihazBelge
    {
        [Key]
        public int CihazBelgeId { get; set; }

        public int CihazId { get; set; }
        public Cihaz Cihaz { get; set; } = default!;

        [Required, StringLength(200)]
        public string BelgeAdi { get; set; } = default!;       // kullanıcının verdiği ad

        [Required, StringLength(50)]
        public string BelgeTuru { get; set; } = default!;      // enum string

        [Required, StringLength(260)]
        public string OrijinalDosyaAdi { get; set; } = default!;

        [StringLength(10)]
        public string DosyaUzantisi { get; set; } = default!;  // .pdf .docx .xlsx

        [StringLength(100)]
        public string MimeType { get; set; } = default!;

        public long BoyutByte { get; set; }

        [Required, StringLength(500)]
        public string StoragePath { get; set; } = default!;    // guid bazlı fiziksel yol

        public int? YukleyenKullaniciId { get; set; }
        public Kullanicilar? YukleyenKullanici { get; set; }

        public DateTime YuklemeTarihi { get; set; } = DateTime.Now;

        public bool IsDeleted { get; set; }
        public DateTime? SilinmeTarihi { get; set; }
    }
}
