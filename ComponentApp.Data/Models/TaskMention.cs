using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Models
{
    public class TaskMention
    {
        public int Id { get; set; }

        public int TaskId { get; set; }
        public IsTakvimGorev Task { get; set; } = null!;

        public int MentionedUserId { get; set; }
        public Kullanicilar MentionedUser { get; set; } = null!;

        public int MentionedByUserId { get; set; }
        public Kullanicilar MentionedByUser { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
