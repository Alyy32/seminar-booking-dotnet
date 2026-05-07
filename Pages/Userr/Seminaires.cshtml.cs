using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models;

namespace Youssef_Cs.Pages.Userr
{
    public class SeminairesModel(ApplicationDbContext context) : PageModel
    {
        public List<Seminaire> Seminaires { get; set; } = new();

        public async Task OnGetAsync(string? search, double? maxPrix, string? lieu)
        {
            var query = context.Seminaires.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => s.Intitule.Contains(search));
            }

            if (maxPrix.HasValue)
            {
                query = query.Where(s => s.Tarif <= maxPrix.Value);
            }

            if (!string.IsNullOrWhiteSpace(lieu))
            {
                query = query.Where(s => s.Lieu.Contains(lieu));
            }

            Seminaires = await query.OrderByDescending(s => s.DateSeminaire).ToListAsync();
        }
    }
}