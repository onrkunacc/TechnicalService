using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{

    public class Cihaz
    {
        [Key]
        public int CihazId { get; set; }

        [Required(ErrorMessage = "Cihaz adı zorunludur.")]
        public string CihazAdi { get; set; }

        [Required(ErrorMessage = "Seri numarası zorunludur.")]
        public string SeriNo { get; set; }

        [ForeignKey("Hastane")]
        public int? HastaneId { get; set; }
        public Hastane? Hastane { get; set; }

        [StringLength(100)]
        public string? Konum { get; set; } 

        [StringLength(50)]
        public string? Durum { get; set; } // Aktif, Arızalı, Serviste, Hurda vb.

        public DateTime? SonBakimTarihi { get; set; }
        public int? SonServisId { get; set; } 
        public string? AktifIslem { get; set; } 

        
        public DateTime? KayitTarihi { get; set; } = DateTime.Now;
        public DateTime? GuncellemeTarihi { get; set; }
        public ICollection<Servis>? Servisler { get; set; }
    }
}
