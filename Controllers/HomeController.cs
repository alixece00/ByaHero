using ByaHero.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ByaHero.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Sample recent activities displayed on the Home page.
            var recents = new List<RecentItem>
            {
                new()
                {
                    Type = "Signboard",
                    Name = "CUBAO - DIVISORIA",
                    Icon = "bi-signpost-split",
                    Controller = "Signage"
                },
                new()
                {
                    Type = "Stop",
                    Name = "Pureza LRT Station",
                    Icon = "bi-geo-alt",
                    Controller = "Trip"
                }
            };

            return View(recents);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
