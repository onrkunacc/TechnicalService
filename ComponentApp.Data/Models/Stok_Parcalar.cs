using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class Stok_Parcalar
    {
        [Key]
        public int StokParcaId { get; set; }      
        [MaxLength(100)]
        public string ParcaAdi { get; set; }     
        [MaxLength(50)]
        public string ParcaSeriNo { get; set; }  
        public int Adet { get; set; }
        public string? StokDurumu { get; set; }
    }
}
