using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    
    public class Kullanicilar
    {
        [Key]
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; }
        public string Sifre {  get; set; }
        public string Email { get; set; }
        public int RolId { get; set; }
        public Rol Rol { get; set; }
        public decimal? Bakiye { get; set; }
        public string? Isim { get; set; }
        public string? Soyisim { get; set; }

        [StringLength(100)]
        public string? Bolge { get; set; }
        public bool Aktif { get; set; } = true;

    }
}
