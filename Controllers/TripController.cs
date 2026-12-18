using Microsoft.AspNetCore.Mvc;

namespace ByaHero.Controllers
{
    public class TripController : Controller
    {
        [HttpGet]
        public IActionResult Index(string? from, string? to, bool submitted = false)
        {
            if (!submitted && from == null && to == null)
            {
                from = "My Location";
                to = "Sta. Mesa";
            }

            ViewBag.From = from ?? "";
            ViewBag.To = to ?? "";
            ViewBag.MissingFrom = submitted && string.IsNullOrWhiteSpace(from);
            ViewBag.MissingTo = submitted && string.IsNullOrWhiteSpace(to);
            ViewBag.SameLocation = !string.IsNullOrWhiteSpace(from) &&
                                   !string.IsNullOrWhiteSpace(to) &&
                                   from.Trim().Equals(to.Trim(), StringComparison.OrdinalIgnoreCase);

            ViewBag.ShowResults = !ViewBag.MissingFrom && !ViewBag.MissingTo && !ViewBag.SameLocation;
            return View();
        }
    }
}
