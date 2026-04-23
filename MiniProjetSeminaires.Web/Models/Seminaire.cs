using System.ComponentModel.DataAnnotations;

namespace MiniProjetSeminaires.Web.Models;

public class Seminaire
{
    [Key]
    public int Code { get; set; }

    [Required]
    [MaxLength(150)]
    public string Intitule { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Lieu { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public double Tarif { get; set; }

    public DateTime DateSeminaire { get; set; }

    [Range(1, 100000)]
    public int NombreMaximal { get; set; }

    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
