using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Youssef_Cs.Pages.Adminn.Specialites
{
    public class IndexModel : PageModel
    {
        public List<dynamic> Specialites { get; set; } = new List<dynamic>();
        public void OnGet() { }
        public void OnPostDelete(int id) { }
    }
}