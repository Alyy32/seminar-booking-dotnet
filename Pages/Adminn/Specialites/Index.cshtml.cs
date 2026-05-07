using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models;

namespace Youssef_Cs.Pages.Adminn.Specialites
{
    public class IndexModel(ApplicationDbContext context) : PageModel
    {
        public List<Specialite> Specialites { get; set; } = new();

        public async Task OnGetAsync()
        {
            Specialites = await context.Specialites.AsNoTracking().OrderBy(s => s.Nom).ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var specialite = await context.Specialites.FindAsync(id);
            if (specialite != null)
            {
                context.Specialites.Remove(specialite);
                await context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}