using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Youssef_Cs.Pages.Adminn.Seminaires
{
    public class IndexModel : PageModel
    {
        public List<dynamic> Seminaires { get; set; } = new List<dynamic>();
        public void OnGet() { }
        public void OnPostDelete(int id) { }
    }
}