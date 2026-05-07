using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models;

namespace Youssef_Cs.Pages.Adminn.Seminaires
{
    public class IndexModel(ApplicationDbContext context) : PageModel
    {
        public List<Seminaire> Seminaires { get; set; } = new();

        public async Task OnGetAsync()
        {
            Seminaires = await context.Seminaires.AsNoTracking().OrderByDescending(s => s.DateSeminaire).ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var seminaire = await context.Seminaires.FindAsync(id);
            if (seminaire != null)
            {
                context.Seminaires.Remove(seminaire);
                await context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}