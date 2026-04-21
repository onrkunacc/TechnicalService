using ComponentApp.Common.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ComponentApp.Services.Interfaces
{
    public interface IHastaneKayitService
    {
        Task<List<HastaneKayitRowDto>> GetRowsAsync(HastaneKayitFilterDto filter, CancellationToken ct);
    }
}
