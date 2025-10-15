using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IDurumService
    {
        IEnumerable<Durum> GetAll();
        Durum? GetById(int id);
    }
}
