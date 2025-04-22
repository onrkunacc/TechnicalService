using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IGecmisIstekService
    {
        List<GecmisIstek> GetAll();
        GecmisIstek GetById(int id);
        GecmisIstek GetByIstekId(int istekId);
        void AddGecmisIstek(GecmisIstek gecmisIstek);
        void UpdateGecmisIstek(GecmisIstek gecmisIstek);
        void DeleteGecmisIstek(int id);

       
    }
}
