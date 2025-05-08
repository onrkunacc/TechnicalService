using ComponentApp.Data.Interfaces;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class CihazService :ICihazService
    {
        private readonly IRepository<Cihaz> _cihazRepository;

        public CihazService(IRepository<Cihaz> cihazRepository)
        {
            _cihazRepository = cihazRepository;
        }

        public IEnumerable<Cihaz> GetAllCihazlar()
        {
            return _cihazRepository.GetAll().Include(c => c.Hastane);
        }

        public Cihaz GetCihazById(int id)
        {
            return _cihazRepository.GetById(id);
        }

        public void AddCihaz(Cihaz cihaz)
        {
            _cihazRepository.Add(cihaz);
        }

        public void UpdateCihaz(Cihaz cihaz)
        {
            _cihazRepository.Update(cihaz);
        }

        public void DeleteCihaz(int id)
        {
            var cihaz = _cihazRepository.GetById(id);
            if (cihaz != null)
            {
                _cihazRepository.Delete(cihaz);
            }
        }
    }
}
