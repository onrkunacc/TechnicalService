using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class Kullanici_Stok
    {
        [Key]
        public int KullaniciStokId { get; set; }

        
        public int? KullaniciId { get; set; }
        
        [MaxLength(100)]
        public string? ParcaAdi { get; set; }
 
        [MaxLength(50)]
        public string? ParcaSeriNo { get; set; }

        public int? Adet { get; set; }
        public virtual Kullanicilar Kullanici { get; set; }
    }
}
