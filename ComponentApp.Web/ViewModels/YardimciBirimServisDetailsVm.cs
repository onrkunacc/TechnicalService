namespace ComponentApp.Web.ViewModels
{
    public class YardimciBirimServisDetailsVm
    {
        public int Id { get; set; }
        public string? FormNo { get; set; }
        public string KurumAdi { get; set; } = "-";
        public string YardimciBirimAdi { get; set; } = "-";
        public string DurumAdi { get; set; } = "-";
        public string CagriNedeniAdi { get; set; } = "-";
        public string ProblemAdi { get; set; } = "-";
        public string PersonelAdi { get; set; } = "-";

        public DateTime? KayitTarihi { get; set; }
        public DateTime? CagriAlinmaTarih { get; set; }
        public DateTime? CozumTarihi { get; set; }
        public DateTime? KapanmaTarih { get; set; }
        public bool KapandiMi { get; set; }

        public string? Detay { get; set; }
        public string? YapilanIsler { get; set; }
        public string? Aciklama { get; set; }
        public string? LabPersonelAdi { get; set; }
    }
}
