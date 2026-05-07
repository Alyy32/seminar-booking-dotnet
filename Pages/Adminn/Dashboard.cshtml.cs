using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models.ViewModels;
using MiniProjetSeminaires.Web.Services;

namespace Youssef_Cs.Pages.Adminn
{
    public class DashboardModel(IStatsService statsService, ApplicationDbContext context) : PageModel
    {
        public StatsViewModel Stats { get; set; } = new();
        public int TotalComptes { get; set; }
        public int TotalUniversitaires { get; set; }
        public int TotalIndustriels { get; set; }

        public async Task OnGetAsync()
        {
            Stats = await statsService.GetStatsAsync();
            TotalComptes = await context.Users.CountAsync();
            TotalUniversitaires = await context.Universitaires.CountAsync();
            TotalIndustriels = await context.Industriels.CountAsync();
        }
    }
}