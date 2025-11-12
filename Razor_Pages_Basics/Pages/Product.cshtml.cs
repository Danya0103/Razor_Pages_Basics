using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPages_Basics.Pages
{
    public class ProductModel : PageModel
    {
        public int ProductId { get; set; }
        public string Color { get; set; }
        public int PageNumber { get; set; }

        public void OnGet(int id, string color, int page)
        {
            ProductId = id;
            Color = color ?? "N/A";
            PageNumber = page;
        }
    }
}