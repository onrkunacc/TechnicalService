using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    
    public class Hastane
    {
        public int HastaneId { get; set; }
        public string HastaneAdi { get; set; }
        public string? Yetkili { get; set; }
        public string? Telefon { get; set; }
        public double? Enlem { get; set; }   // latitude
        public double? Boylam { get; set; }  // longitude
        public ICollection<Cihaz> Cihazlar { get; set; }  // Navigation Property

    }
}
