using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models;

namespace Youssef_Cs.Pages.Userr
{
    public class MesInscriptionsModel(ApplicationDbContext context) : PageModel
    {
        public List<Inscription> Inscriptions { get; set; } = new();

        public async Task OnGetAsync()
        {
            Inscriptions = await context.Inscriptions
                .AsNoTracking()
                .Where(i => i.Participant != null && i.Participant.Email == User.Identity!.Name)
                .Include(i => i.Seminaire)
                .Include(i => i.Participant)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();
        }
    }
}