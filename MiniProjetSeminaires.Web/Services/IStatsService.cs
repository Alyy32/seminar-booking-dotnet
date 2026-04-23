using MiniProjetSeminaires.Web.Models.ViewModels;

namespace MiniProjetSeminaires.Web.Services;

public interface IStatsService
{
    Task<StatsViewModel> GetStatsAsync();
}
