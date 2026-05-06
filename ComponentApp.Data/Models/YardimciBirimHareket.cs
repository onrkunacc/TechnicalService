using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComponentApp.Data.Models
{
    public enum YBHareketTipi
    {
        KonumDegisikligi = 1,
        BakimServisi = 2
    }

    public class YardimciBirimHareket
    {
        [Key]
        public int Id { get; set; }

        // Hangi yardımcı birim
        public int YardimciBirimId { get; set; }
        public YardimciBirim YardimciBirim { get; set; } = default!;

        public YBHareketTipi Tip { get; set; }

        // ── Konum değişikliği ─────────────────────────────────────────
        [ForeignKey("EskiHastane")]
        public int? EskiHastaneId { get; set; }
        public Hastane? EskiHastane { get; set; }

        [ForeignKey("YeniHastane")]
        public int? YeniHastaneId { get; set; }
        public Hastane? YeniHastane { get; set; }

        [StringLength(200)]
        public string? EskiKonum { get; set; }

        [StringLength(200)]
        public string? YeniKonum { get; set; }

        // ── Bakım / servis ────────────────────────────────────────────
        [StringLength(500)]
        public string? BakimAciklama { get; set; }
        public DateTime? BakimTarihi { get; set; }

        // ── Ortak ────────────────────────────────────────────────────
        [StringLength(1000)]
        public string? Not { get; set; }

        [ForeignKey("KaydedenKullanici")]
        public int? KaydedenKullaniciId { get; set; }
        public Kullanicilar? KaydedenKullanici { get; set; }

        public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }
}
