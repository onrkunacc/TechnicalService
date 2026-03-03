using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class IsTakvimGorev
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Baslik { get; set; } = "";

        public string? Aciklama { get; set; }

        [Required]
        public DateTime Baslangic { get; set; }

        public DateTime? Bitis { get; set; }
        public DateTime? SonTarih { get; set; }
        public bool TamamlandiMi { get; set; }

        // ✅ Oluşturan kullanıcı
        [Required]
        public int OlusturanKullaniciId { get; set; }

        // Navigation (Kullanici model adın sizde farklıysa düzeltin)
        public Kullanicilar? OlusturanKullanici { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public ICollection<TaskMention> Mentions { get; set; } = new List<TaskMention>();

    }
}
