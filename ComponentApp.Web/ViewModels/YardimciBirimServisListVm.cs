using ComponentApp.Data.Models;

namespace ComponentApp.Web.ViewModels
{
    public class YardimciBirimServisListVm
    {
        public List<YardimciBirimServis> Active { get; set; } = new();
        public List<YardimciBirimServis> Closed { get; set; } = new();
    }
}
