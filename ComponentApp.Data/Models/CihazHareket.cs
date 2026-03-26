using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{

    public enum HareketTipi
    {
        KonumDegisikligi = 1,
        BakimServisi = 2
    }

    public class CihazHareket
    {
        [Key]
        public int Id { get; set; }

        // Hangi cihaz
        public int CihazId { get; set; }
        public Cihaz? Cihaz { get; set; }

        public HareketTipi Tip { get; set; }

        // ── Konum değişikliği alanları ──────────────────────────────────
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

        // ── Bakım / servis alanları ─────────────────────────────────────
        [StringLength(500)]
        public string? BakimAciklama { get; set; }   // yapılan işlem

        public DateTime? BakimTarihi { get; set; }   // bakım tarihi (manuel)

        // ── Ortak alanlar ───────────────────────────────────────────────
        [StringLength(1000)]
        public string? Not { get; set; }              // ek not

        // Kaydı giren kullanıcı
        [ForeignKey("KaydedenKullanici")]
        public int? KaydedenKullaniciId { get; set; }
        public Kullanicilar? KaydedenKullanici { get; set; }

        public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }
}
