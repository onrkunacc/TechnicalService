using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public enum NotificationSeverity
    {
        Info = 0,
        Success = 1,
        Warning = 2,
        Danger = 3
    }

    public class Notification
    {
        public int Id { get; set; }

        public int UserId { get; set; }                 // Bildirim kime
        public Kullanicilar User { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string Body { get; set; } = "";

        public string EntityType { get; set; } = "Task"; // genelleştirilebilir
        public int EntityId { get; set; }                // örn: IsTakvimGorev.Id

        public NotificationSeverity Severity { get; set; } = NotificationSeverity.Info;

        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ReadAt { get; set; }
    }
}
