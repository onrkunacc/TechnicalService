using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IParcaHareketService
    {
        IEnumerable<ParcaHareket> GetByServisId(int servisId);
        void Add(ParcaHareket hareket);
        void Delete(int id);
        int GetToplamAdetByParcaId(int parcaId);
    }
}
