using MiniProjetSeminaires.Web.Models;
using MiniProjetSeminaires.Web.Models.ViewModels;

namespace MiniProjetSeminaires.Web.Services;

public interface ISeminaireService
{
    Task<List<Seminaire>> GetAllAsync();
    Task<Seminaire?> GetByCodeAsync(int code);
    Task<List<Seminaire>> SearchAsync(SeminaireSearchViewModel filter);
    Task AddAsync(Seminaire seminaire);
    Task UpdateAsync(Seminaire seminaire);
    Task DeleteAsync(int code);
}
