
namespace ByaHero.WebAPI.DTOs
{
    public class TripDto
    {
        public string TripId { get; set; } = string.Empty;

        public string RouteId { get; set; } = string.Empty;

        public string? TripHeadsign { get; set; }

        public string Direction { get; set; } = string.Empty;

        public string? ShapeId { get; set; }
    }
}
