
namespace ComponentApp.Data.Models
{
    public static class CihazBelgeTuru
    {
        public const string CeBelgesi = "CE Belgesi";
        public const string GumrukBelgesi = "Gümrük Belgesi";
        public const string Fatura = "Fatura";
        public const string GarantiBelgesi = "Garanti Belgesi";
        public const string KullaniciKilavuzu = "Kullanım Kılavuzu";
        public const string ServisRaporu = "Servis Raporu";
        public const string TeknikSartname = "Teknik Şartname";
        public const string Diger = "Diğer";

        public static readonly string[] Tumü = new[]
        {
            CeBelgesi, GumrukBelgesi, Fatura, GarantiBelgesi,
            KullaniciKilavuzu, ServisRaporu, TeknikSartname, Diger
        };
    }
}
