using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPages_Basics.Pages
{
    public class FeedbackModel : PageModel
    {
        [BindProperty]
        public string Comment { get; set; }

        public void OnGet()
        {
            ViewData["PostMessage"] = null;
        }

        public void OnPost()
        {
            if (string.IsNullOrEmpty(Comment))
            {
                ViewData["PostMessage"] = "Ѕудь ласка, введ≥ть коментар.";
            }
            else
            {
                ViewData["PostMessage"] = $"ƒ€куЇмо за ваш коментар: \"{Comment}\"";
            }
        }
    }
}
