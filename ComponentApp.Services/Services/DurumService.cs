using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class DurumService : IDurumService
    {
        private readonly ComponentAppDbContext _context;

        public DurumService(ComponentAppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Durum> GetAll() => _context.Durumlar.ToList();

        public Durum? GetById(int id) => _context.Durumlar.Find(id);
    }
}
