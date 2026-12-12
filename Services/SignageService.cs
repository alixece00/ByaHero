
using ByaHero.WebAPI.DTOs;
using ByaHero.WebAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace ByaHero.WebAPI.Services
{
    public class SignageService : ISignageService
    {
        private readonly ByaHeroDbContext _context;

        public SignageService(ByaHeroDbContext context)
        {
            _context = context;
        }

        // FEATURE 1A: Decode signage
        public async Task<SignageResponseDto> DecodeSignageAsync(
            SignageRequestDto request)
        {
            // Validate signage input
            if (string.IsNullOrWhiteSpace(request.SignageText))
            {
                return new SignageResponseDto
                {
                    IsFound = false,
                    Message = "Please enter a signage.",
                    RouteNames = new List<string>()
                };
            }

            string signage = request.SignageText.Trim().ToUpperInvariant();

            var matchingSignages = await _context.Signages
                .Include(s => s.Route)
                .Where(s => s.SignageText.ToUpper() == signage)
                .ToListAsync();

            if (!matchingSignages.Any())
            {
                return new SignageResponseDto
                {
                    IsFound = false,
                    Message = "No matching signage found.",
                    RouteNames = new List<string>()
                };
            }

            var routeNames = matchingSignages
                .Select(s => s.Route.RouteName)
                .Distinct()
                .ToList();

            return new SignageResponseDto
            {
                IsFound = true,
                Message = "Matching route found.",
                RouteNames = routeNames
            };
        }

        // FEATURE 1B: Check route compatibility
        public async Task<RouteCompatibilityDto> CheckRouteCompatibilityAsync(
            SignageRequestDto request)
        {
            // Validate signage input
            if (string.IsNullOrWhiteSpace(request.SignageText))
            {
                return new RouteCompatibilityDto
                {
                    IsCompatible = false,
                    Message = "Please enter a signage."
                };
            }

            // Validate destination input
            if (string.IsNullOrWhiteSpace(request.DestinationText))
            {
                return new RouteCompatibilityDto
                {
                    IsCompatible = false,
                    Message = "Please provide a destination."
                };
            }

            string signage = request.SignageText.Trim().ToUpperInvariant();
            string destination = request.DestinationText.Trim().ToUpperInvariant();

            var matchingSignages = await _context.Signages
                .Include(s => s.Route)
                    .ThenInclude(r => r.Trips)
                        .ThenInclude(t => t.TripStops)
                            .ThenInclude(ts => ts.Stop)
                                .ThenInclude(s => s.Place)
                .Where(s => s.SignageText.ToUpper() == signage)
                .ToListAsync();

            if (!matchingSignages.Any())
            {
                return new RouteCompatibilityDto
                {
                    IsCompatible = false,
                    Message = "No matching signage found.",
                    Destination = destination
                };
            }

            // Check each route individually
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
                           ts.Stop.Place.Aliases.ToUpper().Contains(destination))))
                    ))
                .ToList();

            var matchingStops = compatibleRoutes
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

            bool isCompatible = compatibleRoutes.Any();

            return new RouteCompatibilityDto
            {
                IsCompatible = isCompatible,
                Message = isCompatible
                    ? "The route passes your destination."
                    : "The route does not pass your destination.",
                Destination = destination,
                RouteNames = compatibleRoutes
                    .Select(route => route.RouteName)
                    .ToList(),
                MatchingStops = matchingStops
            };
        }
    }
}
