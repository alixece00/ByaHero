using System.ComponentModel.DataAnnotations;

namespace ByaHero.Models
{
    public class SignageViewModel
    {
        [Required(ErrorMessage = "Please enter a vehicle signage.")]
        [StringLength(200)]
        public string SignageText { get; set; } = string.Empty;

        public string? DestinationText { get; set; }

        public bool IsFound { get; set; }

        public string Message { get; set; } = string.Empty;

        public List<string> RouteNames { get; set; } = new();

        public List<RouteOptionViewModel> RouteOptions { get; set; } = new();

        public bool IsCompatible { get; set; }

        public string Destination { get; set; } = string.Empty;

        public List<string> MatchingStops { get; set; } = new();

        // Map data for all routes matching the signage.
        public List<RouteMapSegmentViewModel> MapSegments { get; set; } = new();

        public List<RouteMapStopViewModel> MapStops { get; set; } = new();
    }

    public class RouteOptionViewModel
    {
        public string RouteId { get; set; } = string.Empty;
        public string RouteName { get; set; } = string.Empty;
    }

    public class RouteMapSegmentViewModel
    {
        public string RouteName { get; set; } = string.Empty;
        public string Direction { get; set; } = string.Empty;
        public List<RouteMapPointViewModel> Points { get; set; } = new();
    }

    public class RouteMapPointViewModel
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public class RouteMapStopViewModel
    {
        public string RouteName { get; set; } = string.Empty;
        public string StopName { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
