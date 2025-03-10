using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IAksiyonService
    {
        IEnumerable<Aksiyon> GetAllAksiyonlar();
        Aksiyon GetAksiyonById(int id);
        void AddAksiyon(Aksiyon aksiyon);
        void DeleteAksiyon(int id);
        void UpdateAksiyon(Aksiyon aksiyon);
    }
}
