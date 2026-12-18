using Microsoft.AspNetCore.Mvc;

namespace ByaHero.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index(bool empty = false)
        {
            ViewBag.HasRecent = !empty;
            return View();
        }
    }
}