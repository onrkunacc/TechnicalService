using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class YardimciBirimServis
    {
        public int Id { get; set; }

        public int KurumId { get; set; }
        public Hastane? Kurum { get; set; }

        public int YardimciBirimId { get; set; }
        public YardimciBirim? YardimciBirim { get; set; }

        public int? CagriNedeniId { get; set; }
        public CagriNedeni? CagriNedeni { get; set; }

        // ✅ Problem manuel giriş: DB'ye yazılacak yeni alan
        [StringLength(500)]
        public string? Problem { get; set; }

        public int? DurumId { get; set; }
        public Durum? Durum { get; set; }

        public int? PersonelId { get; set; }
        public Kullanicilar? Personel { get; set; }

        public int? KaydiYapanId { get; set; }
        public Kullanicilar? KaydiYapan { get; set; }

        public int? KapatanId { get; set; }
        public Kullanicilar? Kapatan { get; set; }

        [StringLength(50)]
        public string? FormNo { get; set; }

        public string? Detay { get; set; }
        public string? Aciklama { get; set; }
        public string? YapilanIsler { get; set; }
        public string? LabPersonelAdi { get; set; }

        public DateTime? CagriAlinmaTarih { get; set; }
        public DateTime? KayitTarihi { get; set; }
        public DateTime? CozumTarihi { get; set; }
        public DateTime? KapanmaTarih { get; set; }
        public DateTime? DuzenlemeTarih { get; set; }
        public DateTime? IslemTarih { get; set; }

        public bool KapandiMi { get; set; } = false;
        public string? Islem { get; set; }
    }
}
