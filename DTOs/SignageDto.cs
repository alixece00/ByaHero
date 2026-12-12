
namespace ByaHero.WebAPI.DTOs
{
    public class SignageDto
    {
        public string SignageId { get; set; } = string.Empty;

        public string RouteId { get; set; } = string.Empty;

        public string SignageText { get; set; } = string.Empty;

        public string Direction { get; set; } = string.Empty;

        public bool IsPrimary { get; set; }

        public string DataStatus { get; set; } = string.Empty;
    }
}
