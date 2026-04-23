using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Models;

namespace MiniProjetSeminaires.Web.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.MigrateAsync();

        var roles = new[] { "Admin", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        const string adminEmail = "admin@seminaires.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRolesAsync(admin, roles);
        }

        if (!await db.Specialites.AnyAsync())
        {
            db.Specialites.AddRange(
                new Specialite { Nom = "Génie Logiciel", Abreviation = "GL" },
                new Specialite { Nom = "Réseaux et Sécurité", Abreviation = "RS" },
                new Specialite { Nom = "Data Science", Abreviation = "DS" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Seminaires.AnyAsync())
        {
            db.Seminaires.AddRange(
                new Seminaire
                {
                    Code = 1,
                    Intitule = "Architecture .NET Moderne",
                    Lieu = "ESPRIM - Salle A1",
                    Tarif = 120,
                    DateSeminaire = DateTime.Today.AddDays(10),
                    NombreMaximal = 30
                },
                new Seminaire
                {
                    Code = 2,
                    Intitule = "Sécurité des API ASP.NET Core",
                    Lieu = "ESPRIM - Salle B2",
                    Tarif = 150,
                    DateSeminaire = DateTime.Today.AddDays(20),
                    NombreMaximal = 25
                },
                new Seminaire
                {
                    Code = 3,
                    Intitule = "Microservices simples avec Docker",
                    Lieu = "ESPRIM - Laboratoire Cloud",
                    Tarif = 180,
                    DateSeminaire = DateTime.Today.AddDays(30),
                    NombreMaximal = 20
                }
            );

            await db.SaveChangesAsync();
        }
    }
}
