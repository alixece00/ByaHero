
namespace ByaHero.WebAPI.DTOs
{
    public class PlaceDto
    {
        public string PlaceId { get; set; } = string.Empty;

        public string PlaceName { get; set; } = string.Empty;

        public string? Aliases { get; set; }

        public string DistrictId { get; set; } = string.Empty;

        public string? Address { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string? PlaceType { get; set; }
    }
}
