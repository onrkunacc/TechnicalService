using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class YedekParca
    {
        public int Id { get; set; }
        public string ParcaNo { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public int Adet { get; set; }
        public int ServisId { get; set; }   
        public Servis? Servis { get; set; }
        public int? ParcaId { get; set; }
        public Parca? Parca { get; set; }
        public ICollection<YedekParca>? YedekParcalarNav { get; set; }
    }
}
