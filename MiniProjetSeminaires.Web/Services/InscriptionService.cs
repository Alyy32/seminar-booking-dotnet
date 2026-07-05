using Microsoft.EntityFrameworkCore;
using MiniProjetSeminaires.Web.Data;
using MiniProjetSeminaires.Web.Models;
using MiniProjetSeminaires.Web.Models.ViewModels;

namespace MiniProjetSeminaires.Web.Services;

public class InscriptionService(ApplicationDbContext db) : IInscriptionService
{
    public async Task<List<Inscription>> GetAllAsync()
    {
        return await db.Inscriptions
            .Include(i => i.Seminaire)
            .Include(i => i.Participant)
            .OrderByDescending(i => i.DateInscription)
            .ToListAsync();
    }

    public async Task<Inscription?> GetByIdAsync(int id)
    {
        return await db.Inscriptions
            .Include(i => i.Seminaire)
            .Include(i => i.Participant)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<Inscription?> AddAsync(InscriptionCreateViewModel model)
    {
        var seminaire = await db.Seminaires
            .Include(s => s.Inscriptions)
            .FirstOrDefaultAsync(s => s.Code == model.SeminaireCode);

        if (seminaire is null)
        {
            return null;
        }

        var inscrits = seminaire.Inscriptions.Count;
        if (inscrits >= seminaire.NombreMaximal)
        {
            return null;
        }

        Participant participant;

        if (model.TypeParticipant == "Industriel")
        {
            participant = new Industriel
            {
                Nom = model.Nom,
                Prenom = model.Prenom,
                Email = model.Email,
                NumeroTelephone = model.NumeroTelephone,
                Fonction = model.Fonction ?? string.Empty,
                NomEntreprise = model.NomEntreprise ?? string.Empty
            };
        }
        else
        {
            participant = new Universitaire
            {
                Nom = model.Nom,
                Prenom = model.Prenom,
                Email = model.Email,
                NumeroTelephone = model.NumeroTelephone,
                Niveau = model.Niveau ?? string.Empty,
                NomInstitut = model.NomInstitut ?? string.Empty,
                SpecialiteId = model.SpecialiteId ?? 1
            };
        }

        db.Participants.Add(participant);
        await db.SaveChangesAsync();

        var inscription = new Inscription
        {
            ParticipantId = participant.Id,
            SeminaireCode = model.SeminaireCode,
            TauxReduction = model.TauxReduction,
            DateInscription = DateTime.UtcNow,
            EstPayee = false,
            DatePaiement = null,
            Seminaire = seminaire,
            Participant = participant
        };

        db.Inscriptions.Add(inscription);
        await db.SaveChangesAsync();
        return inscription;
    }

    public async Task<bool> ConfirmPaymentAsync(int id)
    {
        var inscription = await db.Inscriptions.FirstOrDefaultAsync(i => i.Id == id);
        if (inscription is null)
        {
            return false;
        }

        if (!inscription.EstPayee)
        {
            inscription.EstPayee = true;
            inscription.DatePaiement = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }

        return true;
    }
}
