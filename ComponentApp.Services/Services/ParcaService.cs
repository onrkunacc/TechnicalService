using ComponentApp.Data.Interfaces;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;  // Include metodu için gerekli

namespace ComponentApp.Services.Services
{
    public class ParcaService : IParcaService
    {
        private readonly IRepository<Parca> _parcaRepository;
        private readonly IRepository<Istek> _istekRepository;
        private readonly IRepository<Stok_Parcalar> _stokParcaRepository;
        public ParcaService(IRepository<Parca> parcaRepository, IRepository<Istek> istekRepository,IRepository<Stok_Parcalar> stokParcaRepository)
        {
            _parcaRepository = parcaRepository;
            _istekRepository = istekRepository;
            _stokParcaRepository = stokParcaRepository;

        }

        public void AddIstek(Istek istek)
        {
            istek.TarihSaat = DateTime.Now;
            _istekRepository.Add(istek);
            
        }

        public void AddParca(Parca parca)
        {
            _parcaRepository.Add(parca);   
        }

        public void DeleteParcaById(int id)
        {
            var parca = _parcaRepository.GetById(id);
            if(parca != null) 
            {
                _parcaRepository.Delete(parca);            
            }
        }

        public IQueryable<Parca> GetAllParcalar()
        {
            return _parcaRepository.GetAll();
        }

        public Parca GetParcaById(int id)
        {
            return _parcaRepository.GetById(id);
        }

        public void UpdateParca(Parca parca)
        {
            _parcaRepository.Update(parca);
        }

        public List<Stok_Parcalar> GetStokParcalar()
        {
            return _stokParcaRepository.GetAll().ToList();
        }

    }
}
