using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IHastaneService
    {
        IEnumerable<Hastane> GetAllHastaneler();
        Hastane GetHastaneById(int id);
        void AddHastane(Hastane hastane);
        void UpdateHastane(Hastane hastane);
        void DeleteHastane(int id);

    }
}
