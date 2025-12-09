using ComponentApp.Data.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ComponentApp.Web.ViewModels
{
    public class YeniParcaViewModel
    {
        public List<SelectListItem> Parcalar { get; set; }
        public List<Stok_Parcalar> Stoklar { get; set; }

        public List<SelectListItem> StokDurumlari { get; set; } = new List<SelectListItem>
        {
            new SelectListItem  { Text = "İstanbul - LSP", Value = "ILSP" },
            new SelectListItem  { Text = "Denizli - LSP", Value = "DLSP" },
            new SelectListItem  {Text="Denizli - Sıfır",Value="D0"},
            new SelectListItem  {Text="Antalya - Sıfır",Value="A0"},
            new SelectListItem  {Text="Antalya - 2.El",Value="A2" }
        };
    }
}
