using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    
    public class Parca
    {
        [Key]
        public int ParcaId { get; set; }

        [Required]
        public string ParcaNo { get; set; }

        [Required]
        public string ParcaTanimi { get; set; }

        // Parça bir cihaza aittir
        public int? CihazId { get; set; } // Foreign Key

        [ForeignKey("CihazId")]
        public Cihaz? Cihaz { get; set; } // Navigation Property

        public int? HastaneId { get; set; }
        [ForeignKey("HastaneId")]
        public Hastane? Hastane { get; set;}
    }
}
