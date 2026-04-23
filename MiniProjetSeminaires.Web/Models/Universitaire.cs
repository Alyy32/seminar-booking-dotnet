using System.ComponentModel.DataAnnotations;

namespace MiniProjetSeminaires.Web.Models;

public class Universitaire : Participant
{
    [Required]
    [MaxLength(40)]
    public string Niveau { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string NomInstitut { get; set; } = string.Empty;

    public int SpecialiteId { get; set; }

    public Specialite? Specialite { get; set; }
}
