using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models;

namespace Youssef_Cs.Pages.Adminn.Participants
{
    public class IndexModel(ApplicationDbContext context) : PageModel
    {
        public List<Participant> Participants { get; set; } = new();

        public async Task OnGetAsync()
        {
            var universitaires = await context.Universitaires
                .AsNoTracking()
                .Include(u => u.Specialite)
                .ToListAsync();

            var industriels = await context.Industriels
                .AsNoTracking()
                .ToListAsync();

            Participants = universitaires.Cast<Participant>()
                .Concat(industriels)
                .OrderBy(p => p.Nom)
                .ThenBy(p => p.Prenom)
                .ToList();
        }
    }
}