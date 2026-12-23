using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class Servis
    {
        public int Id { get; set; }

        // İlişkisel Alanlar
        public int KurumId { get; set; }                     // HastaneId ile eşleşecek
        public Hastane? Kurum { get; set; }

        public int? CihazId { get; set; }
        public Cihaz? Cihaz { get; set; }

        // Cihaz silinse bile servis geçmişinde cihaz bilgisi görünsün diye arşivlenen bilgiler
        public string? CihazAdiArsiv { get; set; }
        public string? CihazSeriNoArsiv { get; set; }

        public int? CagriNedeniId { get; set; }              // Yeni tablo: CagriNedenleri
        public CagriNedeni? CagriNedeni { get; set; }

        public int? ProblemAciklamaId { get; set; }          // Yeni tablo: ProblemAciklamalari
        public ProblemAciklama? ProblemAciklama { get; set; }

        public int? DurumId { get; set; }                    // Yeni tablo: Durumlar
        public Durum? Durum { get; set; }

        public int? PersonelId { get; set; }
        public Kullanicilar? Personel { get; set; }

        public int? KaydiYapanId { get; set; }
        public Kullanicilar? KaydiYapan { get; set; }

        public int? KapatanId { get; set; }
        public Kullanicilar? Kapatan { get; set; }

        // Servis Bilgileri
        public string? FormNo { get; set; }
        public string? Detay { get; set; }
        public string? Aciklama { get; set; }
        public string? YapilanIsler { get; set; }
        public string? DigerPersoneller { get; set; }

        // Tarihler
        public DateTime? CagriAlinmaTarih { get; set; }
        public DateTime? AcmaTarihi { get; set; }
        public DateTime? CozumTarihi { get; set; }
        public DateTime? KapanmaTarih { get; set; }
        public DateTime? KayitTarihi { get; set; }
        public DateTime? IslemTarih { get; set; }
        public DateTime? DuzenlemeTarih { get; set; }

        // Durum Bilgileri
        public bool KapandiMi { get; set; } = false;
        public string? Islem { get; set; }

        // Zaman Bilgileri
        public DateTime? SeyahatBaslangic { get; set; }
        public DateTime? SeyahatBitis { get; set; }
        public DateTime? CalismaBaslangic { get; set; }
        public DateTime? CalismaBitis { get; set; }

        public int? SeyahatSaat { get; set; }
        public int? SeyahatDakika { get; set; }
        public int? CalismaSaat { get; set; }
        public int? CalismaDakika { get; set; }

        // Parça Bilgileri
        public string? YedekParcalar { get; set; }

        public string? LabPersonelAdi { get; set; }

        // Koleksiyonlar
        public ICollection<ServisMudahale>? Mudahaleler { get; set; }
        public ICollection<ParcaHareket>? ParcaHareketleri { get; set; }

    }
}