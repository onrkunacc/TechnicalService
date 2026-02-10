using ComponentApp.Data.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class IstekViewModel
    {
        public int IstekId { get; set; }
        [Required(ErrorMessage = "Parça seçimi zorunludur.")]
        public int ParcaId { get; set; }

        [Required(ErrorMessage = "Hastane seçimi zorunludur.")]
        public int HastaneId { get; set; }

        [Required(ErrorMessage = "Aksiyon seçimi zorunludur.")]
        public int AksiyonId { get; set; }

        [Required(ErrorMessage = "Adet zorunludur.")]
        public int Adet { get; set; }
        public int CihazId { get; set; }
        public string Aciklama { get; set; }

        public string CmsTicketNo { get; set; }

        public string KargoAdi { get; set; }

        public string FseStok { get; set; }

        public decimal Cost { get; set; }

        [Required(ErrorMessage = "İstek yapan kullanıcı seçimi zorunludur.")]
        public int IsteyenKullaniciId { get; set; }  // Seçilen kullanıcı

        public int? FseKullaniciId { get; set; }
        [BindNever]
        public List<SelectListItem> Parcalar { get; set; }

        [BindNever]
        public List<SelectListItem> Hastaneler { get; set; }

        [BindNever]
        public List<SelectListItem> Aksiyonlar { get; set; }
        [BindNever]
        public List<SelectListItem> Cihazlar { get; set; }
        // Kullanıcılar için dropdown listesi
        public List<SelectListItem> Kullanicilar { get; set; }

        public List<SelectListItem> FseStoklar { get; set; } = new();  // Dropdown için liste
        public ParcaDurumu ParcaDurumu { get; set; } = ParcaDurumu.OnayBekliyor;
        public List<SelectListItem>? ParcaDurumlari { get; set; }
    }
}
