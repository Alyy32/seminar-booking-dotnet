using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models.ViewModels;
using MiniProjetSeminaires.Web.Services;

namespace MiniProjetSeminaires.Web.Controllers;

[Authorize]
public class InscriptionsController(IInscriptionService inscriptionService, ApplicationDbContext db) : Controller
{
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var data = await inscriptionService.GetAllAsync();
        return View(data);
    }

    public async Task<IActionResult> Create(int seminaireCode)
    {
        var seminaire = await db.Seminaires.FirstOrDefaultAsync(s => s.Code == seminaireCode);
        if (seminaire is null)
        {
            return NotFound();
        }

        ViewBag.Seminaire = seminaire;
        ViewBag.Specialites = new SelectList(await db.Specialites.OrderBy(x => x.Nom).ToListAsync(), "SpecialiteId", "Nom");
        return View(new InscriptionCreateViewModel { SeminaireCode = seminaireCode });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InscriptionCreateViewModel model)
    {
        var seminaire = await db.Seminaires.FirstOrDefaultAsync(s => s.Code == model.SeminaireCode);
        if (seminaire is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Seminaire = seminaire;
            ViewBag.Specialites = new SelectList(await db.Specialites.OrderBy(x => x.Nom).ToListAsync(), "SpecialiteId", "Nom");
            return View(model);
        }

        var ok = await inscriptionService.AddAsync(model);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "Inscription impossible: séminaire complet ou données invalides.");
            ViewBag.Seminaire = seminaire;
            ViewBag.Specialites = new SelectList(await db.Specialites.OrderBy(x => x.Nom).ToListAsync(), "SpecialiteId", "Nom");
            return View(model);
        }

        TempData["Success"] = "Inscription enregistrée avec succès.";
        return RedirectToAction("Index", "Seminaires");
    }
}
