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
    public class YardimciBirimService : IYardimciBirimService
    {
        private readonly IRepository<YardimciBirim> _birimRepo;
        private readonly ComponentAppDbContext _context;

        public YardimciBirimService(IRepository<YardimciBirim> birimRepo, ComponentAppDbContext context)
        {
            _birimRepo = birimRepo;
            _context = context;
        }

        public IEnumerable<YardimciBirim> GetAllBirimler()
        {
            return _birimRepo.GetAll().Include(x => x.Hastane);
        }

        public YardimciBirim GetBirimById(int id)
        {
            return _context.YardimciBirimler
                .Include(x => x.Hastane)
                .FirstOrDefault(x => x.Id == id);
        }

        public void AddBirim(YardimciBirim birim) => _birimRepo.Add(birim);
        public void UpdateBirim(YardimciBirim birim) => _birimRepo.Update(birim);
        public void DeleteBirim(int id)
        {
            var b = _birimRepo.GetById(id);
            if (b != null)
                _birimRepo.Delete(b);
        }
    }
}
