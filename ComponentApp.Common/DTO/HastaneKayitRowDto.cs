using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Common.DTO
{
    public class HastaneKayitRowDto
    {
        public int Id { get; set; }
        public string KayitTuru { get; set; } = "";
        public int? HastaneId { get; set; }
        public string HastaneAdi { get; set; } = "";
        public string Adi { get; set; } = "";
        public string? Marka { get; set; }
        public string? Model { get; set; }
        public string? SeriNo { get; set; }
        public string? Durum { get; set; }
        public string? Konum { get; set; }
        public DateTime? Tarih { get; set; }
        public DateTime? SonBakimTarihi { get; set; }
        public string? Notlar { get; set; }
    }
}
