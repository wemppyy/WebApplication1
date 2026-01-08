using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class Task4Model : PageModel
    {
        public string WelcomeText { get; private set; }
        private readonly IConfiguration _configuration;

        public Task4Model(IConfiguration configuration)
        {
            _configuration = configuration;
            WelcomeText = _configuration["ApplicationInfo:WelcomeText"] ?? "Welcome!";
        }

        public void OnGet()
        {
        }
    }
}
