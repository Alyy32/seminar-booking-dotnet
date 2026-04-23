using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models;
using MiniProjetSeminaires.Web.Models.ViewModels;

namespace MiniProjetSeminaires.Web.Services;

public class SeminaireService(ApplicationDbContext db) : ISeminaireService
{
    public async Task<List<Seminaire>> GetAllAsync()
    {
        return await db.Seminaires.OrderBy(s => s.DateSeminaire).ToListAsync();
    }

    public async Task<Seminaire?> GetByCodeAsync(int code)
    {
        return await db.Seminaires.FirstOrDefaultAsync(s => s.Code == code);
    }

    public async Task<List<Seminaire>> SearchAsync(SeminaireSearchViewModel filter)
    {
        var query = db.Seminaires.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Libelle))
        {
            query = query.Where(s => s.Intitule.Contains(filter.Libelle));
        }

        if (filter.PrixMax.HasValue)
        {
            query = query.Where(s => s.Tarif <= filter.PrixMax.Value);
        }

        if (filter.DateMin.HasValue)
        {
            query = query.Where(s => s.DateSeminaire >= filter.DateMin.Value);
        }

        return await query.OrderBy(s => s.DateSeminaire).ToListAsync();
    }

    public async Task AddAsync(Seminaire seminaire)
    {
        db.Seminaires.Add(seminaire);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Seminaire seminaire)
    {
        db.Seminaires.Update(seminaire);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int code)
    {
        var entity = await db.Seminaires.FirstOrDefaultAsync(s => s.Code == code);
        if (entity is null)
        {
            return;
        }

        db.Seminaires.Remove(entity);
        await db.SaveChangesAsync();
    }
}
