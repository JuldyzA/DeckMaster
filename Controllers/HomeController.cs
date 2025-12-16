using Microsoft.AspNetCore.Mvc;

namespace DeckMaster.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _config;

        public HomeController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            var key = _config["Recaptcha:SiteKey"];
            Console.WriteLine($"SiteKey: {key}");

            return View();
        }

    }
}
