using Microsoft.AspNetCore.Mvc;

namespace CarApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}