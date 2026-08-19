// File: ComponentApp.Data/Models/Cihaz.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComponentApp.Data.Models
{
    // ── YENİ: Mülkiyet durumu enum ──────────────────────────────────────
    public enum OwnershipDurumu
    {
        Belirsiz = 0,
        Rent = 1,   // Kiralık
        Sold = 2    // Satıldı (müşteriye ait)
    }

    public class Cihaz
    {
        [Key]
        public int CihazId { get; set; }

        [Required(ErrorMessage = "Cihaz adı zorunludur.")]
        public string CihazAdi { get; set; } = default!;

        [Required(ErrorMessage = "Seri numarası zorunludur.")]
        public string SeriNo { get; set; } = default!;

        [ForeignKey("Hastane")]
        public int? HastaneId { get; set; }
        public Hastane? Hastane { get; set; }

        [StringLength(100)]
        public string? Konum { get; set; }

        [StringLength(50)]
        public string? Durum { get; set; }

        public DateTime? SonBakimTarihi { get; set; }
        public int? SonServisId { get; set; }
        public string? AktifIslem { get; set; }

        [ForeignKey("SorumluKullanici")]
        public int? SorumluKullaniciId { get; set; }
        public Kullanicilar? SorumluKullanici { get; set; }

        [StringLength(100)]
        public string? Employment { get; set; }

        [StringLength(100)]
        public string? ModuleType { get; set; }

        // ── YENİ: Mülkiyet durumu ────────────────────────────────────────
        public OwnershipDurumu Ownership { get; set; } = OwnershipDurumu.Belirsiz;
        // ─────────────────────────────────────────────────────────────────

        public DateTime? InstallDate { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public DateTime? ImportDate { get; set; }
        public bool IsRefurb { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [NotMapped]
        public int? ProductionAgeYears => InstallDate.HasValue
            ? AgeYears(InstallDate.Value, DateTime.Today) : null;

        [NotMapped]
        public int? ImportAgeYears => ImportDate.HasValue
            ? AgeYears(ImportDate.Value, DateTime.Today) : null;

        private static int AgeYears(DateTime start, DateTime today)
        {
            var years = today.Year - start.Year;
            if (today < start.AddYears(years)) years--;
            return Math.Max(years, 0);
        }

        public DateTime? KayitTarihi { get; set; } = DateTime.Now;
        public DateTime? GuncellemeTarihi { get; set; }

        public ICollection<Servis>? Servisler { get; set; }
    }
}