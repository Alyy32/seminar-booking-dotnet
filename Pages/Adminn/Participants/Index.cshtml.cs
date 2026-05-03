using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Youssef_Cs.Pages.Adminn.Participants
{
    public class IndexModel : PageModel
    {
        public List<dynamic> Participants { get; set; } = new List<dynamic>();
        public void OnGet() { }
    }
}