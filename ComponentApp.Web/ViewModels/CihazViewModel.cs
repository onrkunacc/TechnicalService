using ComponentApp.Data.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Web.ViewModels
{
    public class CihazViewModel
    {
        // 🔹 Ana Bilgiler
        public int CihazId { get; set; }

        [Required(ErrorMessage = "Cihaz adı zorunludur.")]
        [Display(Name = "Cihaz Adı")]
        public string? CihazAdi { get; set; }

        [Required(ErrorMessage = "Seri numarası zorunludur.")]
        [Display(Name = "Seri No")]
        public string SeriNo { get; set; }

        // 🔹 Kurum Bilgisi
        [Required(ErrorMessage = "Hastane seçimi zorunludur.")]
        [Display(Name = "Bağlı Hastane")]
        public int? HastaneId { get; set; }

        [Display(Name = "Hastane Adı")]
        public string? HastaneAdi { get; set; }
        public int? SorumluKullaniciId { get; set; }
        public string? SorumluAdi { get; set; }
        public List<SelectListItem>? Hastaneler { get; set; } = new();

        // 🔹 Durum & Konum Bilgisi
        [Display(Name = "Durum")]
        public string? Durum { get; set; } // Aktif, Arızalı, Serviste vb.

        [Display(Name = "Konum / Birim")]
        public string? Konum { get; set; } // Mikrobiyoloji, Laboratuvar vb.

        [Display(Name = "Aktif İşlem")]
        public string? AktifIslem { get; set; } // Serviste, Kurulumda vb.

        // 🔹 Bakım Bilgileri
        [Display(Name = "Son Bakım Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? SonBakimTarihi { get; set; }

        [Display(Name = "Kayıt Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? KayitTarihi { get; set; }

        [Display(Name = "Güncelleme Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? GuncellemeTarihi { get; set; }

        // Görsel Yardım Alanı (durum rozetleri için)
        public string? DurumBadgeClass
        {
            get
            {
                return Durum switch
                {
                    "Aktif" => "badge bg-success",
                    "Serviste" => "badge bg-warning text-dark",
                    "Arızalı" => "badge bg-danger",
                    _ => "badge bg-secondary"
                };
            }
        }

        public string? DurumIkon
        {
            get
            {
                return Durum switch
                {
                    "Aktif" => "✅",
                    "Serviste" => "🧰",
                    "Arızalı" => "❌",
                    _ => "⚙️"
                };
            }
        }

        public string? Employment { get; set; }
        public string? ModuleType { get; set; }
        public DateTime? InstallDate { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public DateTime? ImportDate { get; set; }
        public bool IsRefurb { get; set; }
        public string? City { get; set; }

        // İstersen view'da göstermek için:
        public int? ProductionAgeYears { get; set; }
        public int? ImportAgeYears { get; set; }
        public List<SelectListItem> Kullanicilar { get; set; } = new();
        public OwnershipDurumu Ownership { get; set; } = OwnershipDurumu.Belirsiz;
        [System.ComponentModel.DataAnnotations.Display(Name = "Mülkiyet Durumu")]
        public string OwnershipAdi => Ownership switch
        {
            OwnershipDurumu.Rent => "🔑 Rent (Kiralık)",
            OwnershipDurumu.Sold => "✅ Sold (Satıldı)",
            _ => "—"
        };

        // Dropdown listeler
        public List<SelectListItem> OwnershipList { get; set; } = new();
        public List<SelectListItem> CihazAdiList { get; set; } = new();
        public List<SelectListItem> ModulTipiList { get; set; } = new();


    }
}
