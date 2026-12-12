
namespace ByaHero.WebAPI.DTOs
{
    public class StopDto
    {
        public string StopId { get; set; } = string.Empty;

        public string StopName { get; set; } = string.Empty;

        public string? Aliases { get; set; }

        public string? PlaceId { get; set; }

        public string DistrictId { get; set; } = string.Empty;

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string? StopType { get; set; }

        public string DataStatus { get; set; } = string.Empty;
    }
}
