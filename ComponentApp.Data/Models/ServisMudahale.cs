using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class ServisMudahale
    {
        public int Id { get; set; }

        // 🔹 Servis ilişkisi
        public int ServisId { get; set; }
        public Servis? Servis { get; set; }

        // 🔹 Personel
        public int PersonelId { get; set; }
        public Kullanicilar? Personel { get; set; }

        // 🔹 Müdahaleye ait temel tarih/saat
        public DateTime Baslangic { get; set; }
        public DateTime? Bitis { get; set; }

        // 🔹 Seyahat zamanı
        public DateTime? SeyahatBaslangic { get; set; }
        public DateTime? SeyahatBitis { get; set; }

        // 🔹 Çalışma zamanı
        public DateTime? CalismaBaslangic { get; set; }
        public DateTime? CalismaBitis { get; set; }

        // 🔹 Müdahale tipi (örn. Servis, Seyahat, Telefon)
        public int? TipId { get; set; }
        public MudahaleTipi? Tip { get; set; }

        // 🔹 Ek bilgiler
        public string? MudahaleEdenler { get; set; }
        public string? Aciklama { get; set; }
    }
}
