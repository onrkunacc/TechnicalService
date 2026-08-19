
using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;

namespace ComponentApp.Services.Services
{
    public class CihazTanimiService : ICihazTanimiService
    {
        private readonly ComponentAppDbContext _context;

        public CihazTanimiService(ComponentAppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<CihazTanimi> GetAll()
            => _context.CihazTanimlari.OrderBy(t => t.Ad).ToList();

        public void Add(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad)) return;
            if (_context.CihazTanimlari.Any(t => t.Ad == ad.Trim())) return;
            _context.CihazTanimlari.Add(new CihazTanimi { Ad = ad.Trim() });
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var t = _context.CihazTanimlari.Find(id);
            if (t != null) { _context.CihazTanimlari.Remove(t); _context.SaveChanges(); }
        }

        public IEnumerable<ModulTipi> GetAllModulTipleri()
            => _context.ModulTipleri.OrderBy(t => t.Ad).ToList();

        public void AddModulTipi(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad)) return;
            if (_context.ModulTipleri.Any(t => t.Ad == ad.Trim())) return;
            _context.ModulTipleri.Add(new ModulTipi { Ad = ad.Trim() });
            _context.SaveChanges();
        }

        public void DeleteModulTipi(int id)
        {
            var t = _context.ModulTipleri.Find(id);
            if (t != null) { _context.ModulTipleri.Remove(t); _context.SaveChanges(); }
        }
    }
}
