using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.ViewModels
{
    public class CihazViewModel
    {
        public int CihazId { get; set; }

        [Required(ErrorMessage = "Cihaz adı zorunludur.")]
        public string? CihazAdi { get; set; }

        [Required(ErrorMessage = "Seri numarası zorunludur.")]
        public string SeriNo { get; set; }

        [Required(ErrorMessage = "Hastane seçimi zorunludur.")]
        public int? HastaneId { get; set; }

        public string? HastaneAdi { get; set; }

        public List<SelectListItem>? Hastaneler { get; set; } = new();
    }
}
