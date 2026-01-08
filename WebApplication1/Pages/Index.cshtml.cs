using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IConfiguration _configuration;
           
        public string CurrentTime { get; private set; }
        public string WelcomeText { get; private set; }

        public IndexModel(ILogger<IndexModel> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            CurrentTime = DateTime.Now.ToString();
            WelcomeText = _configuration["ApplicationInfo:WelcomeText"] ?? "Welcome!";
        }

        public void OnGet()
        {
            CurrentTime = DateTime.Now.ToString();
        }
    }
}
