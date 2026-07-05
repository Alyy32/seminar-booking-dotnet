using System.ComponentModel.DataAnnotations;

namespace MiniProjetSeminaires.Web.Models;

public class Inscription
{
    public int Id { get; set; }

    public int SeminaireCode { get; set; }

    public int ParticipantId { get; set; }

    public DateTime DateInscription { get; set; } = DateTime.UtcNow;

    [Range(0, 100)]
    public double TauxReduction { get; set; }

    public bool EstPayee { get; set; }

    public DateTime? DatePaiement { get; set; }

    public Seminaire? Seminaire { get; set; }

    public Participant? Participant { get; set; }
}
