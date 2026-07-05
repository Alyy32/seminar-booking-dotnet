using Microsoft.AspNetCore.Mvc;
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

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var participant = await context.Participants
                .Include(p => p.Inscriptions)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (participant is null)
            {
                return RedirectToPage();
            }

            if (participant.Inscriptions.Any())
            {
                context.Inscriptions.RemoveRange(participant.Inscriptions);
            }

            context.Participants.Remove(participant);
            await context.SaveChangesAsync();
            return RedirectToPage();
        }
    }
}