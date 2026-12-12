
namespace ByaHero.WebAPI.DTOs
{
    public class SignageRequestDto
    {
        public string SignageText { get; set; } = string.Empty;

        // Optional: provided when the commuter wants
        // to check whether the route passes a destination.
        public string? DestinationText { get; set; }
    }
}
