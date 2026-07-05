namespace MiniProjetSeminaires.Web.Models.ViewModels;

public class StatsViewModel
{
    public int NombreSeminaires { get; set; }
    public int NombreParticipants { get; set; }
    public int NombreInscriptions { get; set; }
    public double ChiffreAffairesBrut { get; set; }
    public double ChiffreAffairesNet { get; set; }
    public int NombrePaiementsConfirmes { get; set; }
    public double MontantEncaisse { get; set; }
}
