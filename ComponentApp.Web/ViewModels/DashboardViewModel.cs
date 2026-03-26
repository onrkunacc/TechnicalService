using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.ViewModels
{
    public class DashboardViewModel
    {
        public int ServisSayisi { get; set; }
        public int ParcaSayisi { get; set; }
        public int YardimciBirimSayisi { get; set; }
        public int DevamEdenServisSayisi { get; set; }
        public int KargosuGelmeyen { get; set; }

        public List<CalendarEventVm> Events { get; set; } = new();

        // ✅ modal dropdown için
        public List<SelectListItem> Kullanicilar { get; set; } = new();
    }
    public class CalendarEventVm
    {
        public string Title { get; set; } = "";
        public DateTime Start { get; set; }
        public DateTime? End { get; set; }
        public string? Url { get; set; }
    }
}
