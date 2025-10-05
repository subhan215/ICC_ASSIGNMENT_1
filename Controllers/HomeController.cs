using Microsoft.AspNetCore.Mvc;

namespace MyAzureApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()  // Introduction Page
        {
            return View();
        }

        public IActionResult Architecture()  // Architecture Page
        {
            return View();
        }

        public IActionResult AzureServices()  // Azure Services Page
        {
            return View();
        }
    }
}
