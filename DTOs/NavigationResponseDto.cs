using ByaHero.Models;

namespace ByaHero.DTOs
{
    public class NavigationResponseDto
    {
        public bool IsFound { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Origin { get; set; } = string.Empty;

        public string Destination { get; set; } = string.Empty;

        public List<NavigationOptionDto> Routes { get; set; } = new();
    }

    public class NavigationOptionDto
    {
        public string RouteId { get; set; } = string.Empty;

        public string RouteName { get; set; } = string.Empty;

        public string TripId { get; set; } = string.Empty;

        public string TransportType { get; set; } = string.Empty;

        public string Direction { get; set; } = string.Empty;

        public string BoardingStop { get; set; } = string.Empty;

        public string AlightingStop { get; set; } = string.Empty;

        public List<string> Signages { get; set; } = new();

        public List<string> Stops { get; set; } = new();

        public List<RouteShape> RouteShape { get; set; } = new();

        public double? DistanceKm { get; set; }

        public double? EstimatedTravelMinutes { get; set; }

        public decimal? EstimatedFare { get; set; }
    }
}
