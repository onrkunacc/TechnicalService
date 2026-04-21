using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Common.DTO
{
    public class HastaneKayitFilterDto
    {
        public int? HastaneId { get; set; }
        public string? KayitTuru { get; set; }
        public string? Durum { get; set; }
        public string? AramaMetni { get; set; }
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
    }
}
