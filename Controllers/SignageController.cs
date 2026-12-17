using ByaHero.Models;
using ByaHero.WebAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ByaHero.Controllers;

public class SignageController(ByaHeroDbContext context) : Controller
{
    public IActionResult Index() // displays the signage decoder page
    {
        return View(new SignageViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken] // decodes the entered vehicle signage
    public async Task<IActionResult> DecodeSignage(
        [Bind("SignageText,DestinationText")] SignageViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.SignageText))
        {
            model.IsFound = false;
            model.Message = "Please enter a signage.";

            return View("Index", model);
        }

        string signage = model.SignageText.Trim().ToUpperInvariant(); // normalize the signage before searching 

        var matchingSignages = await context.Signages // find database records matching the entered signage
            .AsNoTracking()
            .Include(s => s.Route)
            .Where(s => s.SignageText.ToUpper() == signage)
            .ToListAsync();

        if (!matchingSignages.Any())
        {
            model.IsFound = false;
            model.Message = "No matching signage found.";

            return View("Index", model);
        }

        model.RouteNames = matchingSignages // retrieve unique route names associated with the signage
            .Select(s => s.Route.RouteName)
            .Distinct()
            .ToList();

        model.IsFound = true;
        model.Message = "Matching route found.";

        return View("Index", model);

    }

    [HttpPost, ValidateAntiForgeryToken] // checks whether the entered route passes the specified destination.
    public async Task<IActionResult> CheckRouteCompatibility(
        [Bind("SignageText, DestinationText")] SignageViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.SignageText))
        {
            model.IsCompatible = false;
            model.Message = "Please enter a signage.";

            return View("Index", model);
        }

        if (string.IsNullOrWhiteSpace(model.DestinationText))
        {
            model.IsCompatible = false;
            model.Message = "Please provide a destination.";

            return View("Index", model);
        }

        string signage = model.SignageText.Trim().ToUpperInvariant();
        string destination = model.DestinationText.Trim().ToUpperInvariant();

        var matchingSignages = await context.Signages // retrieve matching signages and their related route info
            .AsNoTracking()
            .Include(s => s.Route)
                .ThenInclude(r => r.Trips)
                    .ThenInclude(t => t.TripStops)
                        .ThenInclude(ts => ts.Stop)
                            .ThenInclude(s => s.Place)
            .Where(s => s.SignageText.ToUpper() == signage)
            .ToListAsync();

        if (!matchingSignages.Any())
        {
            model.IsCompatible = false;
            model.Message = "No matching signage found.";
            model.Destination = model.DestinationText;

            return View("Index", model);
        }

        var compatibleRoutes = matchingSignages
            .Select(s => s.Route)
            .DistinctBy(r => r.RouteId)
            .Where(route => route.Trips
                .SelectMany(t => t.TripStops)
                .Any(ts =>
                    ts.Stop.StopName.ToUpper().Contains(destination) ||
                    (ts.Stop.Aliases != null &&
                     ts.Stop.Aliases.ToUpper().Contains(destination)) ||
                    (ts.Stop.Place != null &&
                     (ts.Stop.Place.PlaceName.ToUpper().Contains(destination) ||
                      (ts.Stop.Place.Aliases != null &&
                       ts.Stop.Place.Aliases.ToUpper().Contains(destination))))))
            .ToList();

        model.MatchingStops = compatibleRoutes // retrieve the matching stop names from compatible routes
            .SelectMany(route => route.Trips)
            .SelectMany(trip => trip.TripStops)
            .Select(ts => ts.Stop)
            .Where(stop =>
               stop.StopName.ToUpper().Contains(destination) ||
                (stop.Aliases != null &&
                 stop.Aliases.ToUpper().Contains(destination)) ||
                (stop.Place != null &&
                 (stop.Place.PlaceName.ToUpper().Contains(destination) ||
                  (stop.Place.Aliases != null &&
                   stop.Place.Aliases.ToUpper().Contains(destination)))))
            .Select(stop => stop.StopName)
            .Distinct()
            .ToList();

        model.IsCompatible = compatibleRoutes.Any();
        model.Destination = model.DestinationText;

        model.Message = model.IsCompatible
            ? "The route passes your destination."
            : "The route does not pass your destination.";

        model.RouteNames = compatibleRoutes
            .Select(route => route.RouteName)
            .Distinct()
            .ToList();

        return View("Index", model);

    }
}
