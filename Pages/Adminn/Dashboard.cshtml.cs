using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Youssef_Cs.Pages.Adminn
{
    public class DashboardModel : PageModel
    {
        public int TotalSeminaires { get; set; } = 0;
        public int TotalParticipants { get; set; } = 0;
        public int TotalInscriptions { get; set; } = 0;
        public int TotalComptes { get; set; } = 0;
        public int TotalUniversitaires { get; set; } = 0;
        public int TotalIndustriels { get; set; } = 0;

        public void OnGet() { }
    }
}