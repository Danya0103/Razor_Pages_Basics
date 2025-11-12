using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPages_Basics.Pages
{
    public class InfoModel : PageModel
    {
        public void OnGet()
        {
            ViewData["Greeting"] = "Це важлива інформація, передана через ViewData!";
            ViewData["CurrentDate"] = System.DateTime.Now.ToShortDateString();
        }
    }
}