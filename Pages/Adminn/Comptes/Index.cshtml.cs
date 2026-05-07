using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models;

namespace Youssef_Cs.Pages.Adminn.Comptes
{
    public class IndexModel(ApplicationDbContext context) : PageModel
    {
        public List<(string Id, string Email, string Role)> Comptes { get; set; } = new();

        public async Task OnGetAsync()
        {
            var users = await context.Users.AsNoTracking().ToListAsync();
            var userRoles = await context.UserRoles.AsNoTracking().ToListAsync();
            var roles = await context.Roles.AsNoTracking().ToListAsync();

            Comptes = users.Select(u =>
            {
                var roleId = userRoles.FirstOrDefault(ur => ur.UserId == u.Id)?.RoleId;
                var roleName = roles.FirstOrDefault(r => r.Id == roleId)?.Name ?? "Utilisateur";
                return (u.Id, u.Email ?? string.Empty, roleName);
            }).ToList();
        }
    }
}