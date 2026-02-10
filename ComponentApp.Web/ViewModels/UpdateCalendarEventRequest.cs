namespace ComponentApp.Web.ViewModels
{
    public class UpdateCalendarEventRequest
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public int? AssignedUserId { get; set; }
        public byte? Status { get; set; }
        public string? Description { get; set; }
    }
}
