using Microsoft.AspNetCore.Mvc;
using ByaHero.Models;

namespace ByaHero.Controllers
{
    public class SignboardController : Controller
    {
        private static readonly List<SignboardRoute> Routes = new()
        {
            new SignboardRoute
            {
                Id = 1,
                Signboard = "QUIAPO",
                Origin = "Cubao",
                Destination = "Quiapo",
                FareEstimate = "₱13–₱20",
                MajorStops = new() { "Cubao", "Recto", "Quiapo Church" }
            },
            new SignboardRoute
            {
                Id = 2,
                Signboard = "CUBAO",
                Origin = "Quiapo",
                Destination = "Cubao",
                FareEstimate = "₱15–₱22",
                MajorStops = new() { "Quiapo Church", "Legarda", "Cubao" }
            },
            new SignboardRoute
            {
                Id = 3,
                Signboard = "RECTO",
                Origin = "Sta. Mesa",
                Destination = "Recto",
                FareEstimate = "₱13–₱18",
                MajorStops = new() { "Pureza LRT Station", "Legarda", "Recto" }
            },
            new SignboardRoute
            {
                Id = 4,
                Signboard = "UNITED NATIONS",
                Origin = "Cubao",
                Destination = "United Nations",
                FareEstimate = "₱15–₱25",
                MajorStops = new() { "Cubao", "Quiapo Church", "UN Avenue" }
            }
        };

        [HttpGet]
        public IActionResult Index(string query = "QUIAPO")
        {
            var q = string.IsNullOrWhiteSpace(query) ? "QUIAPO" : query.Trim().ToUpper();
            var match = Routes.FirstOrDefault(r => r.Signboard.Equals(q, StringComparison.OrdinalIgnoreCase));

            ViewBag.Query = q;
            ViewBag.NotFound = match == null;
            return View(match ?? Routes[0]);
        }

        [HttpGet]
        public IActionResult CheckStop(string stopName = "Pureza LRT Station")
        {
            var s = string.IsNullOrWhiteSpace(stopName) ? "Pureza LRT Station" : stopName.Trim();
            var lower = s.ToLower();

            string status = "unknown";
            if (lower.Contains("pureza") || lower.Contains("legarda") || lower.Contains("recto") || lower.Contains("sta. mesa") || lower.Contains("quiapo") || lower.Contains("cubao"))
                status = "reached";
            else if (lower.Contains("tutuban") || lower.Contains("divisoria"))
                status = "not_reached";

            ViewBag.StopName = s;
            ViewBag.Status = status; // reached | not_reached | unknown
            return View();
        }
    }
}
