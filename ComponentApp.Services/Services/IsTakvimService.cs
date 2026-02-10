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
    public class IsTakvimService : IIsTakvimService
    {
        private readonly ComponentAppDbContext _ctx;
        public IsTakvimService(ComponentAppDbContext ctx) => _ctx = ctx;

        public async Task<List<IsTakvimGorev>> GetAllAsync(DateTime? start, DateTime? end)
        {
            var q = _ctx.IsTakvimGorevleri.AsQueryable();

            if (start.HasValue) q = q.Where(x => x.Baslangic >= start.Value.AddDays(-7));
            if (end.HasValue) q = q.Where(x => x.Baslangic <= end.Value.AddDays(7));

            return await q.OrderByDescending(x => x.Baslangic).ToListAsync();
        }

        public Task<IsTakvimGorev?> GetByIdAsync(int id)
            => _ctx.IsTakvimGorevleri.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<int> CreateAsync(IsTakvimGorev gorev)
        {
            _ctx.IsTakvimGorevleri.Add(gorev);
            await _ctx.SaveChangesAsync();
            return gorev.Id;
        }
        public async Task<List<IsTakvimGorev>> GetRangeAsync(DateTime start, DateTime end)
        {
            return await _ctx.IsTakvimGorevleri
                .Include(x => x.OlusturanKullanici)
                .Where(x => x.Baslangic < end && (x.Bitis ?? x.Baslangic) >= start)
                .OrderBy(x => x.Baslangic)
                .ToListAsync();
        }
        public async Task UpdateAsync(IsTakvimGorev gorev)
        {
            _ctx.IsTakvimGorevleri.Update(gorev);
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var e = await _ctx.IsTakvimGorevleri.FindAsync(id);
            if (e == null) return;
            _ctx.IsTakvimGorevleri.Remove(e);
            await _ctx.SaveChangesAsync();
        }
    }
}
