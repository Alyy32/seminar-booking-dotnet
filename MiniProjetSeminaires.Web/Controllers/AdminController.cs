using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniProjetSeminaires.Web.Services;

namespace MiniProjetSeminaires.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(IStatsService statsService) : Controller
{
    public async Task<IActionResult> Dashboard()
    {
        var stats = await statsService.GetStatsAsync();
        return View(stats);
    }
}
