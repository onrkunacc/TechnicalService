using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    
    public class Rol
    {
        [Key]
        public int RolId { get; set; }  
        public string RolAdi { get; set; }
        public ICollection<Kullanicilar> Kullanicilar { get; set; }

    } 
}
