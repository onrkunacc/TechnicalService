using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface INotificationService
    {
        Task<int> CreateAsync(Notification n);
        Task<List<Notification>> GetLatestAsync(int userId, int take = 10);
        Task<int> GetUnreadCountAsync(int userId);

        Task MarkAsReadAsync(int userId, int notificationId);
        Task MarkAllAsReadAsync(int userId);

        Task<bool> TryCompleteTaskFromNotificationAsync(int userId, int notificationId);
    }
}
