using ComponentApp.Data.Models;

namespace ComponentApp.Web.ViewModels
{
    public class ServisListViewModel
    {
        public List<Servis> DevamEdenServisler { get; set; } = new();
        public List<Servis> KapanmisServisler { get; set; } = new();

        // İstatistiksel alanlar
        public int ToplamServis => DevamEdenServisler.Count + KapanmisServisler.Count;
        public int DevamEdenSayisi => DevamEdenServisler.Count;
        public int KapanmisSayisi => KapanmisServisler.Count;
    }
}
