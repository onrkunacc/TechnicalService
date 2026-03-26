using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface ICihazHareketService
    {
        Task<List<CihazHareket>> GetByCihazAsync(int cihazId);
        Task<CihazHareket> AddAsync(CihazHareket hareket);
        Task DeleteAsync(int id);
    }
}
