using MiniProjetSeminaires.Web.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniProjetSeminaires.Web.Models.ViewModels;

public class SeminaireSearchViewModel
{
    public string? Libelle { get; set; }

    [Range(0, 1000000)]
    public double? PrixMax { get; set; }

    public DateTime? DateMin { get; set; }

    public List<Seminaire> Resultats { get; set; } = new();
}
