using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces 
{
    public interface ICihazService
    {
        IEnumerable<Cihaz> GetAllCihazlar();
        Cihaz GetCihazById(int id);
        void AddCihaz(Cihaz Cihaz);
        void UpdateCihaz(Cihaz Cihaz);  
        void DeleteCihaz(int id);
        IEnumerable<(int Id, string Text)> GetCihazSelectItemsByHastane(int hastaneId);

    }
}
