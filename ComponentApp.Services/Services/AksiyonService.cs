using ComponentApp.Data.Interfaces;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class AksiyonService : IAksiyonService
    {
        private readonly IRepository<Aksiyon> _aksiyonRepository;
        public AksiyonService(IRepository<Aksiyon> aksiyonRepository)
        {
            _aksiyonRepository = aksiyonRepository; 
        }
        public void AddAksiyon(Aksiyon aksiyon)
        {
            _aksiyonRepository.Add(aksiyon);
        }

        public void DeleteAksiyon(int id)
        {
            var aksiyon = _aksiyonRepository.GetById(id);
            if (aksiyon != null)
            {
                _aksiyonRepository.Delete(aksiyon);
            }
        }

        public Aksiyon GetAksiyonById(int id)
        {
            return _aksiyonRepository.GetById(id);
        }

        public IEnumerable<Aksiyon> GetAllAksiyonlar()
        {
            return _aksiyonRepository.GetAll().ToList();
        }

        public void UpdateAksiyon(Aksiyon aksiyon)
        {
            _aksiyonRepository.Update(aksiyon);
        }
    }
}
