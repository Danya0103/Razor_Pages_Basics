using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace YourProjectName.Pages
{
    public class HelloModel : PageModel
    {
        public string Message { get; set; }

        public void OnGet()
        {
            Message = "Привіт, студент!";
        }
    }
}
