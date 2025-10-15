using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class ParcaHareket
    {
        public int Id { get; set; }
        public int ParcaId { get; set; }
        public int Adet { get; set; }
        public int ServisId { get; set; }
        public int KullaniciId { get; set; }
        public DateTime Tarih { get; set; }

        // Navigation
        public Parca? Parca { get; set; }
        public Servis? Servis { get; set; }
        public Kullanicilar? Kullanici { get; set; }
    }
}
