
using ByaHero.Data;
using ByaHero.DTOs;
using ByaHero.Models;
using Microsoft.EntityFrameworkCore;

namespace ByaHero.Services
{
    public class NavigationService : INavigationService
    {
        private readonly ByaHeroDbContext _context;

        public NavigationService(ByaHeroDbContext context)
        {
            _context = context;
        }

        public async Task<NavigationResponseDto> FindRoutesAsync(
            NavigationRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Origin) ||
                string.IsNullOrWhiteSpace(request.Destination))
            {
                throw new ArgumentException(
                    "Origin and destination are required.");
            }

            string origin = request.Origin.Trim();
            string destination = request.Destination.Trim();

            if (string.Equals(
                origin,
                destination,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Origin and destination must be different.");
            }

            var response = new NavigationResponseDto
            {
                Origin = origin,
                Destination = destination
            };

            var trips = await _context.Trips
                .AsNoTracking()
                .Include(t => t.Route)
                    .ThenInclude(r => r.Signages)
                .Include(t => t.TripStops)
                    .ThenInclude(ts => ts.Stop)
                        .ThenInclude(s => s.Place)
                .AsSplitQuery()
                .ToListAsync();

            foreach (var trip in trips)
            {
                var orderedStops = trip.TripStops
                    .OrderBy(ts => ts.StopSequence)
                    .ToList();

                var originStops = orderedStops
                    .Where(ts => MatchesStop(ts.Stop, origin))
                    .ToList();

                var destinationStops = orderedStops
                    .Where(ts => MatchesStop(ts.Stop, destination))
                    .ToList();

                foreach (var boarding in originStops)
                {
                    foreach (var alighting in destinationStops)
                    {
                        if (boarding.StopSequence >= alighting.StopSequence)
                        {
                            continue;
                        }

                        var journeyStops = orderedStops
                            .Where(ts =>
                                ts.StopSequence >= boarding.StopSequence &&
                                ts.StopSequence <= alighting.StopSequence)
                            .ToList();

                        // Use the existing RouteShape model.
                        var routeShape = new List<RouteShape>();

                        foreach (var tripStop in journeyStops)
                        {
                            if (tripStop.Stop.Latitude.HasValue &&
                                tripStop.Stop.Longitude.HasValue)
                            {
                                routeShape.Add(new RouteShape
                                {
                                    ShapeId = trip.ShapeId ?? trip.TripId,
                                    Sequence = tripStop.StopSequence,
                                    Latitude = (decimal)tripStop.Stop.Latitude.Value,
                                    Longitude = (decimal)tripStop.Stop.Longitude.Value
                                });
                            }
                        }

                        double? distanceKm =
                            CalculateJourneyDistance(journeyStops);

                        double? estimatedMinutes = null;

                        if (distanceKm.HasValue &&
                            trip.Route.AvgSpeedKph.HasValue &&
                            trip.Route.AvgSpeedKph.Value > 0)
                        {
                            estimatedMinutes = Math.Round(
                                distanceKm.Value /
                                (double)trip.Route.AvgSpeedKph.Value * 60,
                                2);
                        }

                        decimal? estimatedFare = null;

                        if (distanceKm.HasValue &&
                            trip.Route.BaseFare.HasValue &&
                            trip.Route.PerKmFare.HasValue &&
                            trip.Route.FreeKm.HasValue)
                        {
                            decimal additionalKm = Math.Max(
                                0m,
                                (decimal)distanceKm.Value -
                                trip.Route.FreeKm.Value);

                            estimatedFare = Math.Round(
                                trip.Route.BaseFare.Value +
                                additionalKm *
                                trip.Route.PerKmFare.Value,
                                2);
                        }

                        var signages = trip.Route.Signages
                            .Where(s => string.Equals(
                                s.Direction,
                                trip.Direction,
                                StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(s => s.IsPrimary)
                            .Select(s => s.SignageText)
                            .Distinct()
                            .ToList();

                        response.Routes.Add(new NavigationOptionDto
                        {
                            RouteId = trip.RouteId,
                            RouteName = trip.Route.RouteName,
                            TripId = trip.TripId,
                            TransportType = trip.Route.TransportType,
                            Direction = trip.Direction,
                            BoardingStop = boarding.Stop.StopName,
                            AlightingStop = alighting.Stop.StopName,
                            Signages = signages,
                            Stops = journeyStops
                                .Select(ts => ts.Stop.StopName)
                                .ToList(),
                            RouteShape = routeShape,
                            DistanceKm = distanceKm.HasValue
                                ? Math.Round(distanceKm.Value, 2)
                                : null,
                            EstimatedTravelMinutes = estimatedMinutes,
                            EstimatedFare = estimatedFare
                        });
                    }
                }
            }

            response.Routes = response.Routes
                .OrderBy(r =>
                    r.EstimatedTravelMinutes ?? double.MaxValue)
                .ThenBy(r =>
                    r.DistanceKm ?? double.MaxValue)
                .ToList();

            response.IsFound = response.Routes.Any();

            response.Message = response.IsFound
                ? "Available routes found."
                : "No direct route found between the selected locations.";

            return response;
        }

        private static bool MatchesStop(Stop stop, string location)
        {
            return ContainsText(stop.StopName, location) ||
                   ContainsText(stop.Aliases, location) ||
                   ContainsText(stop.StopId, location) ||
                   ContainsText(stop.PlaceId, location) ||
                   ContainsText(stop.Place?.PlaceName, location) ||
                   ContainsText(stop.Place?.Aliases, location);
        }

        private static bool ContainsText(
            string? source,
            string search)
        {
            return !string.IsNullOrWhiteSpace(source) &&
                   source.Contains(
                       search,
                       StringComparison.OrdinalIgnoreCase);
        }

        private static double? CalculateJourneyDistance(
            List<TripStop> stops)
        {
            if (stops.Count < 2)
            {
                return null;
            }

            double distance = 0;

            for (int i = 0; i < stops.Count - 1; i++)
            {
                var current = stops[i].Stop;
                var next = stops[i + 1].Stop;

                if (!current.Latitude.HasValue ||
                    !current.Longitude.HasValue ||
                    !next.Latitude.HasValue ||
                    !next.Longitude.HasValue)
                {
                    return null;
                }

                distance += CalculateDistanceKm(
                    (double)current.Latitude.Value,
                    (double)current.Longitude.Value,
                    (double)next.Latitude.Value,
                    (double)next.Longitude.Value);
            }

            return distance;
        }

        private static double CalculateDistanceKm(
            double lat1,
            double lon1,
            double lat2,
            double lon2)
        {
            const double earthRadiusKm = 6371;

            double dLat = (lat2 - lat1) * Math.PI / 180;
            double dLon = (lon2 - lon1) * Math.PI / 180;

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) *
                Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            a = Math.Clamp(a, 0, 1);

            double c = 2 * Math.Atan2(
                Math.Sqrt(a),
                Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }
    }
}
