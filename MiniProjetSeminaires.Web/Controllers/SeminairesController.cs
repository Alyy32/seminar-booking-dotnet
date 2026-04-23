using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniProjetSeminaires.Web.Models;
using MiniProjetSeminaires.Web.Models.ViewModels;
using MiniProjetSeminaires.Web.Services;

namespace MiniProjetSeminaires.Web.Controllers;

[Authorize]
public class SeminairesController(ISeminaireService seminaireService) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(SeminaireSearchViewModel filter)
    {
        filter.Resultats = await seminaireService.SearchAsync(filter);
        return View(filter);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdminList()
    {
        var data = await seminaireService.GetAllAsync();
        return View(data);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new Seminaire { DateSeminaire = DateTime.Today.AddDays(7), NombreMaximal = 20 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Seminaire model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await seminaireService.AddAsync(model);
        return RedirectToAction(nameof(AdminList));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var seminaire = await seminaireService.GetByCodeAsync(id);
        if (seminaire is null)
        {
            return NotFound();
        }

        return View(seminaire);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(Seminaire model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await seminaireService.UpdateAsync(model);
        return RedirectToAction(nameof(AdminList));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var seminaire = await seminaireService.GetByCodeAsync(id);
        if (seminaire is null)
        {
            return NotFound();
        }

        return View(seminaire);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await seminaireService.DeleteAsync(id);
        return RedirectToAction(nameof(AdminList));
    }
}
