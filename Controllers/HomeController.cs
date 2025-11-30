using Microsoft.AspNetCore.Mvc;

namespace Superjet.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
