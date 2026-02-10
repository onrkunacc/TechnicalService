namespace ComponentApp.Web.ViewModels
{
    public class CalendarEventDto
    {
        public int id { get; set; }
        public string title { get; set; } = "";
        public DateTime start { get; set; }
        public DateTime? end { get; set; }
        public bool allDay { get; set; } = false;

        public string? url { get; set; }

        public int? assignedUserId { get; set; }
        public string? assignedUserName { get; set; }

        public int createdByUserId { get; set; }
        public string? createdByUserName { get; set; }

        public byte status { get; set; }
        public int? servisId { get; set; }
    }
}
