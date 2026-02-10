// File: ComponentApp.Data/Models/Cihaz.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComponentApp.Data.Models
{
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
        public string? Durum { get; set; } // Aktif, Arızalı, Serviste, Hurda vb.

        public DateTime? SonBakimTarihi { get; set; }
        public int? SonServisId { get; set; }
        public string? AktifIslem { get; set; }

        // yeni kolonlar 
        [StringLength(100)]
        public string? Employment { get; set; } // Klinik Kimya, Hormon, Hepatit, Hemogram vb.

        [StringLength(100)]
        public string? ModuleType { get; set; } // C8000, i2, cd ruby vb.

        public DateTime? InstallDate { get; set; } // Kurulum tarihi
        public DateTime? ManufactureDate { get; set; } // Man. date
        public DateTime? ImportDate { get; set; } // Import date

        public bool IsRefurb { get; set; } // refurb mı?

        [StringLength(100)]
        public string? City { get; set; }

        // 🔸 DB'de tutma: her gün değişir, hesaplanmış alan olmalı
        [NotMapped]
        public int? ProductionAgeYears => InstallDate.HasValue ? AgeYears(InstallDate.Value, DateTime.Today) : null;

        [NotMapped]
        public int? ImportAgeYears => ImportDate.HasValue ? AgeYears(ImportDate.Value, DateTime.Today) : null;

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
