using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class GecmisIstek
    {
        [Key]
        public int GecmisIstekId { get; set; }

        public int IstekId { get; set; } // Orijinal İstek Id'si

        public string? ParcaNo { get; set; }

        public string? ParcaTanimi { get; set; }

        public int Adet { get; set; }

        public string? HastaneAdi { get; set; }

        public string? SeriNo { get; set; }

        public string? IsteyenKullaniciAdi { get; set; }

        public string? AksiyonTanimi { get; set; }

        public string? KargoAdi { get; set; }

        public string? FseStok { get; set; }

        public string? CmsTicketNo { get; set; }

        public DateTime? TarihSaat { get; set; }

        public decimal? Cost { get; set; }

        public bool GeldiMi { get; set; }

        public DateTime? GeldiTarih { get; set; }  // Geldiği tarih

        public string? GeldiKullaniciAdi { get; set; }  // İşaretleyen kullanıcı
        public string? FseKullaniciAdi { get; set; }
        public int? FseKullaniciId { get; set; }
    }
}
