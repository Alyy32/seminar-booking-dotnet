using System.ComponentModel.DataAnnotations;

namespace MiniProjetSeminaires.Web.Models.ViewModels;

public class InscriptionCreateViewModel
{
    public int SeminaireCode { get; set; }

    [Required]
    [MaxLength(80)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Prenom { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string NumeroTelephone { get; set; } = string.Empty;

    [Required]
    public string TypeParticipant { get; set; } = "Universitaire";

    public string? Niveau { get; set; }
    public string? NomInstitut { get; set; }
    public int? SpecialiteId { get; set; }

    public string? Fonction { get; set; }
    public string? NomEntreprise { get; set; }

    [Range(0, 100)]
    public double TauxReduction { get; set; }
}
