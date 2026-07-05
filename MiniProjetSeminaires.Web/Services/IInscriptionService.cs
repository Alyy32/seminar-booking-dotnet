using MiniProjetSeminaires.Web.Models;
using MiniProjetSeminaires.Web.Models.ViewModels;

namespace MiniProjetSeminaires.Web.Services;

public interface IInscriptionService
{
    Task<List<Inscription>> GetAllAsync();
    Task<Inscription?> GetByIdAsync(int id);
    Task<Inscription?> AddAsync(InscriptionCreateViewModel model);
    Task<bool> ConfirmPaymentAsync(int id);
}
