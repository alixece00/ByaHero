using Byahero.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Byahero.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var recents = new List<RecentItem>
    {
        new() { Type = "Signboard", Name = "CUBAO - DIVISORIA", Icon = "bi-signpost-split", Controller = "Decoder" },
        new() { Type = "Stop", Name = "Pureza LRT Station", Icon = "bi-geo-alt", Controller = "PlanTrip" }
    };
            return View(recents);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
