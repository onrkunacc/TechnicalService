using ComponentApp.Data.Models;

namespace ComponentApp.Web.ViewModels
{
    public class ParcaHareketViewModel
    {
        public int ServisId { get; set; }
        public int ParcaId { get; set; }
        public int Adet { get; set; }

        public IEnumerable<Parca>? Parcalar { get; set; }
        public IEnumerable<ParcaHareket>? EklenmisParcalar { get; set; }
    }
}
