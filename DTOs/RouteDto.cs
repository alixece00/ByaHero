
namespace ByaHero.WebAPI.DTOs
{
    public class RouteDto
    {
        public string RouteId { get; set; } = string.Empty;

        public string RouteName { get; set; } = string.Empty;

        public string TransportType { get; set; } = string.Empty;

        public string? OriginDistrict { get; set; }

        public string? DestinationDistrict { get; set; }

        public decimal? AvgSpeedKph { get; set; }

        public decimal? BaseFare { get; set; }

        public decimal? PerKmFare { get; set; }

        public decimal? FreeKm { get; set; }

        public int? HeadwayMinutes { get; set; }

        public string DataStatus { get; set; } = string.Empty;
    }
}
