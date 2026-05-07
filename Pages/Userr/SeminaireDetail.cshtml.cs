using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models;

namespace Youssef_Cs.Pages.Userr
{
    public class SeminaireDetailModel(ApplicationDbContext context) : PageModel
    {
        public Seminaire? Seminaire { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Seminaire = await context.Seminaires.AsNoTracking().FirstOrDefaultAsync(s => s.Code == id);
            return Seminaire is null ? NotFound() : Page();
        }

        public IActionResult OnPost(int seminaireCode)
        {
            return RedirectToPage("/Userr/SeminaireDetail", new { id = seminaireCode });
        }
    }
}