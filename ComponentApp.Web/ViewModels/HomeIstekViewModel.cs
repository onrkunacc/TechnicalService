using ComponentApp.Data.Models;

namespace ComponentApp.Web.ViewModels
{
    public class HomeIstekViewModel
    {
        public int IstekId { get; set; }
        public string ParcaNo { get; set; }
        public string ParcaTanimi { get; set; }
        public int Adet { get; set; }
        public string HastaneAdi { get; set; }
        public string SeriNo { get; set; }
        public string IsteyenKullaniciAdi { get; set; }
        public string AksiyonTanimi { get; set; }
        public string FseKullaniciAdi { get; set; }
        public string CmsTicketNo { get; set; }
        public string TarihSaat { get; set; }
        public decimal Cost { get; set; }
        public bool GeldiMi { get; set; }
        public string? Aciklama { get; set; }  // ✔️ Ekle
        public ParcaDurumu ParcaDurumu { get; set; }

    }
}
