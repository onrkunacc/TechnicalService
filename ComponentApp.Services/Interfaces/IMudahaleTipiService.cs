using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IMudahaleTipiService
    {
        IEnumerable<MudahaleTipi> GetAll();
        MudahaleTipi? GetById(int id);
        void Add(MudahaleTipi entity);
        void Update(MudahaleTipi entity);
        void Delete(int id);
    }
}
