// ComponentApp.Services/Services/YardimciBirimHareketService.cs
using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Services.Services
{
    public class YardimciBirimHareketService : IYardimciBirimHareketService
    {
        private readonly ComponentAppDbContext _context;

        public YardimciBirimHareketService(ComponentAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<YardimciBirimHareket>> GetByYardimciBirimAsync(int yardimciBirimId)
        {
            return await _context.YardimciBirimHareketleri
                .AsNoTracking()
                .Include(h => h.EskiHastane)
                .Include(h => h.YeniHastane)
                .Include(h => h.KaydedenKullanici)
                .Where(h => h.YardimciBirimId == yardimciBirimId)
                .OrderByDescending(h => h.KayitTarihi)
                .ToListAsync();
        }

        public async Task<List<YardimciBirimHareket>> GetAllAsync(
            int[]? hastaneIds = null,
            DateTime? baslangic = null,
            DateTime? bitis = null)
        {
            var q = _context.YardimciBirimHareketleri
                .AsNoTracking()
                .Include(h => h.YardimciBirim)
                .Include(h => h.EskiHastane)
                .Include(h => h.YeniHastane)
                .Include(h => h.KaydedenKullanici)
                .AsQueryable();

            if (hastaneIds?.Length > 0)
                q = q.Where(h => (h.EskiHastaneId.HasValue && hastaneIds.Contains(h.EskiHastaneId.Value))
                               || (h.YeniHastaneId.HasValue && hastaneIds.Contains(h.YeniHastaneId.Value)));

            if (baslangic.HasValue)
                q = q.Where(h => h.KayitTarihi >= baslangic.Value);

            if (bitis.HasValue)
                q = q.Where(h => h.KayitTarihi <= bitis.Value.AddDays(1));

            return await q.OrderByDescending(h => h.KayitTarihi).ToListAsync();
        }

        public async Task<YardimciBirimHareket> AddAsync(YardimciBirimHareket hareket)
        {
            hareket.KayitTarihi = DateTime.Now;
            _context.YardimciBirimHareketleri.Add(hareket);
            await _context.SaveChangesAsync();
            return hareket;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.YardimciBirimHareketleri.FindAsync(id);
            if (entity != null)
            {
                _context.YardimciBirimHareketleri.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
