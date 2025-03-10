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
    public class HastaneService : IHastaneService
    {
        private readonly IRepository<Hastane> _hastaneRepository;

        public HastaneService(IRepository<Hastane> hastaneRepository)
        {
            _hastaneRepository = hastaneRepository;
        }

        public IEnumerable<Hastane> GetAllHastaneler()
        {
            return _hastaneRepository.GetAll();
        }

        public Hastane GetHastaneById(int id)
        {
            return _hastaneRepository.GetById(id);
        }

        public void AddHastane(Hastane hastane)
        {
            _hastaneRepository.Add(hastane);
        }

        public void UpdateHastane(Hastane hastane)
        {
            _hastaneRepository.Update(hastane);
        }

        public void DeleteHastane(int id)
        {
            var hastane = _hastaneRepository.GetById(id);
            if (hastane != null)
            {
                _hastaneRepository.Delete(hastane);
            }
        }
    }
}
