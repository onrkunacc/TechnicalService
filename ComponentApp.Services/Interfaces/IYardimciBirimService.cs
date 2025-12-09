using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IYardimciBirimService
    {
        IEnumerable<YardimciBirim> GetAllBirimler();
        YardimciBirim GetBirimById(int id);
        void AddBirim(YardimciBirim birim);
        void UpdateBirim(YardimciBirim birim);
        void DeleteBirim(int id);
    }
}
