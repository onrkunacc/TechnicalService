namespace ComponentApp.Web.ViewModels
{
    public class CalendarUpsertDto
    {
        public int? Id { get; set; }
        public string Baslik { get; set; } = null!;
        public string? Aciklama { get; set; }
        public DateTime Baslangic { get; set; }
        public DateTime? Bitis { get; set; }
        public DateTime? SonTarih { get; set; }
        public bool TamamlandiMi { get; set; }
    }
}
