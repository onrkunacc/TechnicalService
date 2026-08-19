// File: ComponentApp.Data/Models/CihazTanimi.cs
using System.ComponentModel.DataAnnotations;

namespace ComponentApp.Data.Models
{
    /// <summary>
    /// Admin panelinden yönetilebilir cihaz adları listesi
    /// </summary>
    public class CihazTanimi
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Ad { get; set; } = "";
    }

    /// <summary>
    /// Admin panelinden yönetilebilir modül tipleri listesi
    /// </summary>
    public class ModulTipi
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Ad { get; set; } = "";
    }
}