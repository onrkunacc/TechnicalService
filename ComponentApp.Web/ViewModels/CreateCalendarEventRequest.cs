namespace ComponentApp.Web.ViewModels
{
    public class CreateCalendarEventRequest
    {
        public string Title { get; set; } = "";
        public DateTime Start { get; set; }
        public DateTime? End { get; set; }
        public int? AssignedUserId { get; set; }
        public int? ServisId { get; set; }
        public string? Description { get; set; }
    }
}
