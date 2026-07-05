using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models.ViewModels;
using MiniProjetSeminaires.Web.Services;

namespace Youssef_Cs.Pages.Userr
{
    public class InscriptionModel(ApplicationDbContext db, IInscriptionService inscriptionService) : PageModel
    {
        [BindProperty]
        public InscriptionCreateViewModel Input { get; set; } = new();

        public SelectList Specialites { get; set; } = default!;

        public MiniProjetSeminaires.Web.Models.Seminaire? Seminaire { get; set; }

        public async Task<IActionResult> OnGetAsync(int seminaireCode)
        {
            Seminaire = await db.Seminaires.FirstOrDefaultAsync(s => s.Code == seminaireCode);
            if (Seminaire is null)
            {
                return NotFound();
            }

            Specialites = new SelectList(await db.Specialites.OrderBy(x => x.Nom).ToListAsync(), "SpecialiteId", "Nom");
            Input.SeminaireCode = seminaireCode;
            if (!string.IsNullOrWhiteSpace(User.Identity?.Name))
            {
                Input.Email = User.Identity.Name;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Seminaire = await db.Seminaires.FirstOrDefaultAsync(s => s.Code == Input.SeminaireCode);
            if (Seminaire is null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(User.Identity?.Name))
            {
                Input.Email = User.Identity.Name;
            }

            if (!ModelState.IsValid)
            {
                Specialites = new SelectList(await db.Specialites.OrderBy(x => x.Nom).ToListAsync(), "SpecialiteId", "Nom");
                return Page();
            }

            var ok = await inscriptionService.AddAsync(Input);
            if (!ok)
            {
                ModelState.AddModelError(string.Empty, "Inscription impossible: séminaire complet ou données invalides.");
                Specialites = new SelectList(await db.Specialites.OrderBy(x => x.Nom).ToListAsync(), "SpecialiteId", "Nom");
                return Page();
            }

            TempData["Success"] = "Inscription enregistrée avec succès.";
            return RedirectToPage("/Userr/MesInscriptions");
        }
    }
}
