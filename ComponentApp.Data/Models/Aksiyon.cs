using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    
    public class Aksiyon
    {
        [Key]
        public int AksiyonId { get; set;}
        [Required]
        [MaxLength(255)]
        public string AksiyonTanimi { get; set;}
        public DateTime? TarihSaat {  get; set;}
        public ICollection<Istek> Istekler { get; set; }
    }
}
