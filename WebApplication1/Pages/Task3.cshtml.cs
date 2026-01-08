using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public partial class Task3Model : PageModel
    {
        public string CurrentTime { get; set; }

        public void OnGet()
        {
            CurrentTime = DateTime.Now.ToString("T");
        }
    }
}

