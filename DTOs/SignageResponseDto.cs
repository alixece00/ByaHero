
namespace ByaHero.WebAPI.DTOs
{
    public class SignageResponseDto
    {
        public bool IsFound { get; set; }

        public string Message { get; set; } = string.Empty;

        public List<string> RouteNames { get; set; } = new();
    }
}
