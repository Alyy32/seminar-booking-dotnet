using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Youssef_Cs.Pages.Adminn.Inscriptions
{
    public class IndexModel : PageModel
    {
        public List<dynamic> Inscriptions { get; set; } = new List<dynamic>();
        public void OnGet() { }
    }
}