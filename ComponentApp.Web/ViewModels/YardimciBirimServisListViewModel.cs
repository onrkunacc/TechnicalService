using ComponentApp.Data.Models;

namespace ComponentApp.Web.ViewModels
{
    public class YardimciBirimServisListViewModel
    {
        public List<YardimciBirimServis> DevamEden { get; set; } = new();
        public List<YardimciBirimServis> Kapanmis { get; set; } = new();
    }
}
