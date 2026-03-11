using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Common.DTO
{
    public class RaporFilterDto
    {
        public DateTime? Baslangic { get; set; }
        public DateTime? Bitis { get; set; }

        public int? KurumId { get; set; }
        public int? CihazId { get; set; }
        public int? PersonelId { get; set; }
        public string? SeriNo { get; set; }

        public int? CagriNedeniId { get; set; }
        public int? ProblemAciklamaId { get; set; }
        public int? DurumId { get; set; }
    }
}
