using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.ViewModels
{
    public class RaporViewModel
    {
        // Filter
        public DateTime? Baslangic { get; set; }
        public DateTime? Bitis { get; set; }
        public int? KurumId { get; set; }
        public int? CihazId { get; set; }
        public string? SeriNo { get; set; }          // ← YENİ
        public int? PersonelId { get; set; }
        public int? CagriNedeniId { get; set; }
        public int? ProblemAciklamaId { get; set; }
        public int? DurumId { get; set; }

        // Dropdowns
        public List<SelectListItem> Hastaneler { get; set; } = new();
        public List<SelectListItem> Cihazlar { get; set; } = new();
        public List<string> SeriNolar { get; set; } = new();   // ← YENİ (string liste, SelectListItem değil)
        public List<SelectListItem> Personeller { get; set; } = new();
        public List<SelectListItem> CagriNedenleri { get; set; } = new();
        public List<SelectListItem> ProblemAciklamalari { get; set; } = new();
        public List<SelectListItem> Durumlar { get; set; } = new();

        // KPI
        public int ToplamServis { get; set; }
        public int DevamEden { get; set; }
        public int Kapanmis { get; set; }

        // Chart data
        public List<string> PersonelLabels { get; set; } = new();
        public List<int> PersonelValues { get; set; } = new();
        public List<string> CihazLabels { get; set; } = new();
        public List<int> CihazValues { get; set; } = new();
        public List<string> HastaneLabels { get; set; } = new();
        public List<int> HastaneValues { get; set; } = new();
        public List<string> ProblemLabels { get; set; } = new();
        public List<int> ProblemValues { get; set; } = new();

        // Table
        public List<RaporRowVm> Rows { get; set; } = new();
    }

    public class RaporRowVm
    {
        public int Id { get; set; }
        public string FormNo { get; set; } = "";
        public string Kurum { get; set; } = "";
        public string Cihaz { get; set; } = "";
        public string SeriNo { get; set; } = "";     // ← YENİ
        public string Durum { get; set; } = "";
        public string CagriNedeni { get; set; } = "";
        public string Problem { get; set; } = "";
        public string Personel { get; set; } = "";
        public DateTime? KayitTarihi { get; set; }
    }
}