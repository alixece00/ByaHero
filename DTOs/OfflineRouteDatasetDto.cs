
using ByaHero.WebAPI.Models;
using Microsoft.AspNetCore.Components;

namespace ByaHero.WebAPI.DTOs
{
    public class OfflineRouteDatasetDto
    {
        public string Version { get; set; } = string.Empty;

        public DateTime? LastUpdated { get; set; }

        public string? Description { get; set; }

        public List<DistrictDto> Districts { get; set; } = new();

        public List<PlaceDto> Places { get; set; } = new();

        public List<RouteDto> Routes { get; set; } = new();

        public List<StopDto> Stops { get; set; } = new();

        public List<TripDto> Trips { get; set; } = new();

        public List<TripStopDto> TripStops { get; set; } = new();

        public List<RouteShapeDto> RouteShapes { get; set; } = new();

        public List<SignageDto> Signages { get; set; } = new();
    }
}
