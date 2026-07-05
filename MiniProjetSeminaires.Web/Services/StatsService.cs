using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models.ViewModels;

namespace MiniProjetSeminaires.Web.Services;

public class StatsService(ApplicationDbContext db) : IStatsService
{
    public async Task<StatsViewModel> GetStatsAsync()
    {
        var inscriptions = await db.Inscriptions
            .Include(i => i.Seminaire)
            .ToListAsync();

        var brut = inscriptions.Sum(i => i.Seminaire?.Tarif ?? 0);
        var net = inscriptions.Sum(i => (i.Seminaire?.Tarif ?? 0) * (1 - (i.TauxReduction / 100.0)));
        var paiementsConfirmees = inscriptions.Where(i => i.EstPayee).ToList();
        var montantEncaisse = paiementsConfirmees.Sum(i => (i.Seminaire?.Tarif ?? 0) * (1 - (i.TauxReduction / 100.0)));

        return new StatsViewModel
        {
            NombreSeminaires = await db.Seminaires.CountAsync(),
            NombreParticipants = await db.Participants.CountAsync(),
            NombreInscriptions = inscriptions.Count,
            ChiffreAffairesBrut = brut,
            ChiffreAffairesNet = net,
            NombrePaiementsConfirmes = paiementsConfirmees.Count,
            MontantEncaisse = montantEncaisse
        };
    }
}
