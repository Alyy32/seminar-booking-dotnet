using System.ComponentModel.DataAnnotations;

namespace MiniProjetSeminaires.Web.Models;

public class Industriel : Participant
{
    [Required]
    [MaxLength(100)]
    public string Fonction { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string NomEntreprise { get; set; } = string.Empty;
}
