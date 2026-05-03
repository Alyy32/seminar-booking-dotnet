using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Youssef_Cs.Pages.Userr
{
    public class MesInscriptionsModel : PageModel
    {
        public List<dynamic> Inscriptions { get; set; } = new List<dynamic>();

        public void OnGet()
        {
            // Backend will fill this later
        }
    }
}