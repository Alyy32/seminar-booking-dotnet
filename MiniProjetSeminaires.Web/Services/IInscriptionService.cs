using MiniProjetSeminaires.Web.Models;
using MiniProjetSeminaires.Web.Models.ViewModels;

namespace MiniProjetSeminaires.Web.Services;

public interface IInscriptionService
{
    Task<List<Inscription>> GetAllAsync();
    Task<bool> AddAsync(InscriptionCreateViewModel model);
}
