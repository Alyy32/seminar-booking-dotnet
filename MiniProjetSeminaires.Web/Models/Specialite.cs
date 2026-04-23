using System.ComponentModel.DataAnnotations;

namespace MiniProjetSeminaires.Web.Models;

public class Specialite
{
    public int SpecialiteId { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Abreviation { get; set; } = string.Empty;

    public ICollection<Universitaire> Universitaires { get; set; } = new List<Universitaire>();
}
