using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class YardimciBirim
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Birim adı zorunludur.")]
        [StringLength(150)]
        public string BirimAdi { get; set; } // Örn: UPS, Klima, Yazıcı

        [StringLength(100)]
        public string? Marka { get; set; }

        [StringLength(100)]
        public string? Model { get; set; }

        [StringLength(100)]
        public string? SeriNo { get; set; }

        [ForeignKey("Hastane")]
        public int HastaneId { get; set; }
        public Hastane Hastane { get; set; }

        [StringLength(50)]
        public string? Durum { get; set; } // Aktif, Arızalı, Serviste

        [StringLength(100)]
        public string? Konum { get; set; }

        public DateTime? KurulumTarihi { get; set; }
        public DateTime? SonBakimTarihi { get; set; }

        public string? Notlar { get; set; }
    }
}
