using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class Index1Model : PageModel
    {
        public string Text { get; set; }

        public void OnGet()
        {
             Text = "Hello, World!";
        }
    }
}
