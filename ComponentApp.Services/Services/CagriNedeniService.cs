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
    public class CagriNedeniService : ICagriNedeniService
    {
        private readonly ComponentAppDbContext _context;

        public CagriNedeniService(ComponentAppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<CagriNedeni> GetAll() => _context.CagriNedenleri.ToList();

        public CagriNedeni? GetById(int id) => _context.CagriNedenleri.Find(id);
    }
}
