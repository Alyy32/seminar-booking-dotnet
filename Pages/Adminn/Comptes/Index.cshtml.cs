using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Youssef_Cs.Pages.Adminn.Comptes
{
    public class IndexModel : PageModel
    {
        public List<dynamic> Comptes { get; set; } = new List<dynamic>();
        public void OnGet() { }
    }
}