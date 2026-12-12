
namespace ByaHero.WebAPI.DTOs
{
    public class RouteCompatibilityDto
    {
        public bool IsCompatible { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Destination { get; set; } = string.Empty;

        public List<string> RouteNames { get; set; } = new();

        public List<string> MatchingStops { get; set; } = new();
    }
}
