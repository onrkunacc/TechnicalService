using ComponentApp.Data.Context;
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
    public class GecmisIstekService : IGecmisIstekService
    {
        private readonly IRepository<GecmisIstek> _gecmisIstekRepository;
        private readonly ComponentAppDbContext _context;

        public GecmisIstekService(IRepository<GecmisIstek> gecmisIstekRepository,ComponentAppDbContext context)
        {
            _gecmisIstekRepository = gecmisIstekRepository;
            _context = context;
        }

        public List<GecmisIstek> GetAll()
        {
            return _gecmisIstekRepository.GetAll().ToList();
        }

        public GecmisIstek GetById(int id)
        {
            return _gecmisIstekRepository.GetById(id);
        }
        public GecmisIstek GetByIstekId(int istekId)
        {
            return _context.GecmisIstekler.FirstOrDefault(g => g.IstekId == istekId);
        }
        public void AddGecmisIstek(GecmisIstek gecmisIstek)
        {
            _gecmisIstekRepository.Add(gecmisIstek);
            _gecmisIstekRepository.Save();
        }

        public void UpdateGecmisIstek(GecmisIstek gecmisIstek)
        {
            _gecmisIstekRepository.Update(gecmisIstek);
            _gecmisIstekRepository.Save();
        }

        public void DeleteGecmisIstek(int id)
        {
            var gecmisIstek = _gecmisIstekRepository.GetById(id);
            if (gecmisIstek != null)
            {
                _gecmisIstekRepository.Delete(gecmisIstek);
                _gecmisIstekRepository.Save();
            }
        }
    }
}
