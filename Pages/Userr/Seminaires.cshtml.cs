using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Youssef_Cs.Pages.Userr
{
    public class SeminairesModel : PageModel
    {
        public List<dynamic> Seminaires { get; set; } = new List<dynamic>();

        public void OnGet(string? search, double? maxPrix, string? lieu)
        {
            // Backend will fill this later
        }
    }
}