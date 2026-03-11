using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Common.DTO
{
    public class RaporPdfDto
    {
        public string Baslik { get; set; } = "Servis Raporu";
        public DateTime UretimTarihi { get; set; } = DateTime.Now;

        public RaporFilterDto Filter { get; set; } = new();

        // KPI
        public int ToplamServis { get; set; }
        public int DevamEden { get; set; }
        public int Kapanmis { get; set; }

        // Özet tablolar
        public List<KeyValueItem> PersonelKarsilastirma { get; set; } = new();
        public List<KeyValueItem> CihazKarsilastirma { get; set; } = new();
        public List<KeyValueItem> HastaneKarsilastirma { get; set; } = new();
        public List<KeyValueItem> ProblemKarsilastirma { get; set; } = new();

        // Detay liste (istersen)
        public List<RaporServisRow> Detaylar { get; set; } = new();
    }

    public class KeyValueItem
    {
        public string Ad { get; set; } = "";
        public int Sayı { get; set; }
    }

    public class RaporServisRow
    {
        public string FormNo { get; set; } = "";
        public string Kurum { get; set; } = "";
        public string Cihaz { get; set; } = "";
        public string SeriNo { get; set; } = "";
        public string Durum { get; set; } = "";
        public string CagriNedeni { get; set; } = "";
        public string Problem { get; set; } = "";
        public string Personel { get; set; } = "";
        public DateTime? KayitTarihi { get; set; }
    }
}
