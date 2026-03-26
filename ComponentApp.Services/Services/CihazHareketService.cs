using ComponentApp.Data.Context;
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
    public class CihazHareketService : ICihazHareketService
    {
        private readonly ComponentAppDbContext _context;

        public CihazHareketService(ComponentAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CihazHareket>> GetByCihazAsync(int cihazId)
        {
            return await _context.CihazHareketleri
                .AsNoTracking()
                .Include(h => h.EskiHastane)
                .Include(h => h.YeniHastane)
                .Include(h => h.KaydedenKullanici)
                .Where(h => h.CihazId == cihazId)
                .OrderByDescending(h => h.KayitTarihi)
                .ToListAsync();
        }

        public async Task<CihazHareket> AddAsync(CihazHareket hareket)
        {
            hareket.KayitTarihi = DateTime.Now;
            _context.CihazHareketleri.Add(hareket);
            await _context.SaveChangesAsync();
            return hareket;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.CihazHareketleri.FindAsync(id);
            if (entity != null)
            {
                _context.CihazHareketleri.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
