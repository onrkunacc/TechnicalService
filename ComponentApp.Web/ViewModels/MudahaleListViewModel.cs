using ComponentApp.Data.Models;

namespace ComponentApp.Web.ViewModels
{
    public class MudahaleListViewModel
    {
        public int ServisId { get; set; }
        public string? ServisFormNo { get; set; }
        public List<ServisMudahale>? Mudahaleler { get; set; }
    }
}
