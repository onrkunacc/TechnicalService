using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class NobetTakvimi
    {
        public int Id { get; set; }

        public int KullaniciId { get; set; }
        public Kullanicilar? Kullanici { get; set; }

        public DateTime Tarih { get; set; }   // sadece gün — saat 00:00:00

        public string? Not { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}
