using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class CalendarTaskDto
    {
        public int? Id { get; set; }

        [Required, MaxLength(200)]
        public string Baslik { get; set; } = "";

        public string? Aciklama { get; set; }

        [Required]
        public DateTime? Baslangic { get; set; }

        public DateTime? Bitis { get; set; }
        public DateTime? SonTarih { get; set; }
        public bool TamamlandiMi { get; set; }

       
        [Required]
        public int? OlusturanKullaniciId { get; set; }
        public List<int> MentionedUserIds { get; set; } = new();
    }
}
