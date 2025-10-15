using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class MudahaleTipiService : IMudahaleTipiService
    {
        private readonly ComponentAppDbContext _context;
        private readonly ILogger<MudahaleTipiService> _logger;

        public MudahaleTipiService(ComponentAppDbContext context, ILogger<MudahaleTipiService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<MudahaleTipi> GetAll()
        {
            return _context.MudahaleTipleri.ToList();
        }

        public MudahaleTipi? GetById(int id)
        {
            return _context.MudahaleTipleri.Find(id);
        }

        public void Add(MudahaleTipi entity)
        {
            _context.MudahaleTipleri.Add(entity);
            _context.SaveChanges();
        }

        public void Update(MudahaleTipi entity)
        {
            _context.MudahaleTipleri.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.MudahaleTipleri.Find(id);
            if (entity != null)
            {
                _context.MudahaleTipleri.Remove(entity);
                _context.SaveChanges();
            }
        }
    }
}
