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
        public async Task<List<int>> GetMentionedUserIdsAsync(int taskId)
        {
            return await _ctx.TaskMentions
                .Where(x => x.TaskId == taskId)
                .Select(x => x.MentionedUserId)
                .ToListAsync();
        }

        public async Task SetMentionsAsync(int taskId, List<int> mentionedUserIds, int mentionedByUserId)
        {
            mentionedUserIds = (mentionedUserIds ?? new()).Where(x => x > 0).Distinct().ToList();

            var existing = await _ctx.TaskMentions.Where(x => x.TaskId == taskId).ToListAsync();
            var existingIds = existing.Select(x => x.MentionedUserId).ToHashSet();

            // remove
            var toRemove = existing.Where(x => !mentionedUserIds.Contains(x.MentionedUserId)).ToList();
            if (toRemove.Count > 0) _ctx.TaskMentions.RemoveRange(toRemove);

            // add
            var toAdd = mentionedUserIds.Where(x => !existingIds.Contains(x)).ToList();
            foreach (var uid in toAdd)
            {
                _ctx.TaskMentions.Add(new TaskMention
                {
                    TaskId = taskId,
                    MentionedUserId = uid,
                    MentionedByUserId = mentionedByUserId,
                    CreatedAt = DateTime.Now
                });
            }

            await _ctx.SaveChangesAsync();
        }

    }
}
