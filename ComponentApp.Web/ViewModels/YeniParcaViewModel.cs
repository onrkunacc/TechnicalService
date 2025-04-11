using ComponentApp.Data.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.ViewModels
{
    public class YeniParcaViewModel
    {
        public List<SelectListItem> Parcalar { get; set; }
        public List<Stok_Parcalar> Stoklar { get; set; }
    }
}
