using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    
    public class Cihaz
    {
        [Key]
        public int CihazId { get; set; }

        public string? CihazAdi { get; set; }

        [Required]
        public string SeriNo { get; set; }

        // Bir cihazın birden çok parçası olabilir
        public ICollection<Parca> Parcalar { get; set; } // Navigation Property
    }
}
