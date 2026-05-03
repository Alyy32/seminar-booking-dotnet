using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Youssef_Cs.Pages.Userr
{
    public class SeminaireDetailModel : PageModel
    {
        public dynamic? Seminaire { get; set; }

        public void OnGet(int id)
        {
            // Backend will fill this later
        }

        public void OnPost(int seminaireCode)
        {
            // Backend will handle inscription later
        }
    }
}