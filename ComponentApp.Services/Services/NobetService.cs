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
    public class NobetService : INobetService
    {
        private readonly ComponentAppDbContext _context;

        public NobetService(ComponentAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<NobetTakvimi>> GetTodayAsync()
        {
            var today = DateTime.Today;
            return await _context.NobetTakvimleri
                .Include(x => x.Kullanici)
                .Where(x => x.Tarih == today)
                .OrderBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<List<NobetTakvimi>> GetWeekAsync(DateTime date)
        {
            // Haftanın başı: Pazartesi
            int diff = ((int)date.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            var weekStart = date.Date.AddDays(-diff);
            var weekEnd = weekStart.AddDays(7);

            return await _context.NobetTakvimleri
                .Include(x => x.Kullanici)
                .Where(x => x.Tarih >= weekStart && x.Tarih < weekEnd)
                .OrderBy(x => x.Tarih)
                .ToListAsync();
        }

        public async Task<List<NobetTakvimi>> GetMonthAsync(int year, int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            return await _context.NobetTakvimleri
                .Include(x => x.Kullanici)
                .Where(x => x.Tarih >= start && x.Tarih < end)
                .OrderBy(x => x.Tarih)
                .ToListAsync();
        }

        public async Task<NobetTakvimi> UpsertAsync(int kullaniciId, DateTime tarih, string? not = null)
        {
            var day = tarih.Date;

            var existing = await _context.NobetTakvimleri
                .FirstOrDefaultAsync(x => x.Tarih == day && x.KullaniciId == kullaniciId);

            if (existing != null)
            {
                existing.Not = not;
                await _context.SaveChangesAsync();
                return existing;
            }

            var entity = new NobetTakvimi
            {
                KullaniciId = kullaniciId,
                Tarih = day,
                Not = not,
                OlusturmaTarihi = DateTime.Now
            };

            _context.NobetTakvimleri.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.NobetTakvimleri.FindAsync(id);
            if (entity != null)
            {
                _context.NobetTakvimleri.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
