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
    public class NotificationService : INotificationService
    {
        private readonly ComponentAppDbContext _db;     
        private readonly IIsTakvimService _isTakvimService;

        public NotificationService(ComponentAppDbContext db, IIsTakvimService isTakvimService)
        {
            _db = db;
            _isTakvimService = isTakvimService;
        }

        public async Task<int> CreateAsync(Notification n)
        {
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
            return n.Id;
        }

        public Task<List<Notification>> GetLatestAsync(int userId, int take = 10)
        {
            return _db.Notifications
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .Take(take)
                .ToListAsync();
        }

        public Task<int> GetUnreadCountAsync(int userId)
        {
            return _db.Notifications.CountAsync(x => x.UserId == userId && !x.IsRead);
        }

        public async Task MarkAsReadAsync(int userId, int notificationId)
        {
            var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == notificationId && x.UserId == userId);
            if (n == null) return;

            if (!n.IsRead)
            {
                n.IsRead = true;
                n.ReadAt = DateTime.Now;
                await _db.SaveChangesAsync();
            }
        }

        public async Task MarkAllAsReadAsync(int userId)
        {
            var list = await _db.Notifications
                .Where(x => x.UserId == userId && !x.IsRead)
                .ToListAsync();

            if (list.Count == 0) return;

            foreach (var n in list)
            {
                n.IsRead = true;
                n.ReadAt = DateTime.Now;
            }
            await _db.SaveChangesAsync();
        }

        // Bildirim üzerinden "Tamamlandı" aksiyonu
        public async Task<bool> TryCompleteTaskFromNotificationAsync(int userId, int notificationId)
        {
            var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == notificationId && x.UserId == userId);
            if (n == null) return false;
            if (n.EntityType != "Task") return false;

            var task = await _isTakvimService.GetByIdAsync(n.EntityId);
            if (task == null) return false;

            task.TamamlandiMi = true;
            await _isTakvimService.UpdateAsync(task);

            // İsterseniz bildirimi okundu yapalım
            if (!n.IsRead)
            {
                n.IsRead = true;
                n.ReadAt = DateTime.Now;
                await _db.SaveChangesAsync();
            }

            return true;
        }
    }
}
