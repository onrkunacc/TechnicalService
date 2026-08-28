// File: ComponentApp.Web/ViewModels/ParcaRaporViewModel.cs
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.ViewModels
{
    public class ParcaRaporFilterDto
    {
        public DateTime? Baslangic { get; set; }
        public DateTime? Bitis { get; set; }
        public int? KullaniciId { get; set; }
        public int? ParcaId { get; set; }
        public int? HastaneId { get; set; }
    }

    public class ParcaRaporViewModel
    {
        public DateTime? Baslangic { get; set; }
        public DateTime? Bitis { get; set; }
        public int? KullaniciId { get; set; }
        public int? ParcaId { get; set; }
        public int? HastaneId { get; set; }

        public List<SelectListItem> Kullanicilar { get; set; } = new();
        public List<SelectListItem> Parcalar { get; set; } = new();
        public List<SelectListItem> Hastaneler { get; set; } = new();

        // ── KPI ──────────────────────────────────────────────────────────
        public int ToplamKullanimAdedi { get; set; }
        public int FarkliParcaSayisi { get; set; }
        public int FarkliKullaniciSayisi { get; set; }
        public int ToplamHareketSayisi { get; set; }

        // ── Kullanıcı bazlı ──────────────────────────────────────────────
        public List<KullaniciParcaOzet> KullaniciBazli { get; set; } = new();

        // ── Parça bazlı ──────────────────────────────────────────────────
        public List<ParcaKullanimOzet> ParcaBazli { get; set; } = new();

        // ── Hastane bazlı ────────────────────────────────────────────────
        public List<HastaneParcaOzet> HastaneBazli { get; set; } = new();

        // ── Detay liste (son 200) ────────────────────────────────────────
        public List<ParcaHareketDetayRow> Detaylar { get; set; } = new();

        // ── Güncel stok durumu (ayrı bölüm) ──────────────────────────────
        public List<StokDurumRow> StokDurumu { get; set; } = new();
    }

    public class KullaniciParcaOzet
    {
        public string Ad { get; set; } = "";
        public int ToplamAdet { get; set; }
        public int ServisSayisi { get; set; }
        public int FarkliParcaSayisi { get; set; }
    }

    public class ParcaKullanimOzet
    {
        public string ParcaAdi { get; set; } = "";
        public string ParcaNo { get; set; } = "";
        public int ToplamKullanilan { get; set; }
        public int MevcutStok { get; set; }
        public int KullanimSayisi { get; set; }
    }

    public class HastaneParcaOzet
    {
        public string HastaneAdi { get; set; } = "";
        public int ToplamAdet { get; set; }
        public int FarkliParcaSayisi { get; set; }
    }

    public class ParcaHareketDetayRow
    {
        public string Kullanici { get; set; } = "";
        public string ParcaAdi { get; set; } = "";
        public string ParcaNo { get; set; } = "";
        public int Adet { get; set; }
        public string Hastane { get; set; } = "";
        public string ServisFormNo { get; set; } = "";
        public int ServisId { get; set; }
        public DateTime Tarih { get; set; }
    }

    public class StokDurumRow
    {
        public string ParcaAdi { get; set; } = "";
        public string ParcaNo { get; set; } = "";
        public int MevcutStok { get; set; }
        public string? StokDurumu { get; set; }
        public int Son30GunKullanim { get; set; }
    }
}