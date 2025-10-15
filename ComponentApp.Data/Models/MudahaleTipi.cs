using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class MudahaleTipi
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;

        public ICollection<ServisMudahale>? Mudahaleler { get; set; }
    }
}
