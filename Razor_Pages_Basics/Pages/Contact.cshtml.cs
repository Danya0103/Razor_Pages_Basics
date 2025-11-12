using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPages_Basics.Pages
{
    public class ContactModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; }

        public string Message { get; set; }

        public void OnGet()
        {
            Message = "Введіть ваше ім'я у форму.";
        }

        public void OnPost()
        {
            if (string.IsNullOrEmpty(Name))
            {
                Message = "Будь ласка, введіть ім'я.";
            }
            else
            {
                Message = $"Привіт, {Name}!";
            }
        }
    }
}