using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Common.DTO
{
    public class RaporPdfRequestDto
    {
        public string Baslik { get; set; } = "Servis Raporu";
        public DateTime? Baslangic { get; set; }
        public DateTime? Bitis { get; set; }

        public int ToplamServis { get; set; }
        public int DevamEdenServis { get; set; }
        public int KapanmisServis { get; set; }

        // İstersen özet tabloları da DTO ile taşı
        public List<RaporServisSatirDto> Satirlar { get; set; } = new();
    }

    public class RaporServisSatirDto
    {
        public string FormNo { get; set; } = "";
        public string Kurum { get; set; } = "";
        public string Cihaz { get; set; } = "";
        public string SeriNo { get; set; } = "";
        public string CagriNedeni { get; set; } = "";
        public string Problem { get; set; } = "";
        public string Durum { get; set; } = "";
        public string KaydiYapan { get; set; } = "";
        public string Kapatan { get; set; } = "";
        public DateTime? KayitTarihi { get; set; }
    }
}
