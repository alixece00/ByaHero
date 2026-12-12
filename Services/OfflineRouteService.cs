
using ByaHero.WebAPI.Data;
using ByaHero.WebAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ByaHero.WebAPI.Services
{
    public class OfflineRouteService : IOfflineRouteService
    {
        private readonly ByaHeroDbContext _context;

        public OfflineRouteService(ByaHeroDbContext context)
        {
            _context = context;
        }

        // Retrieves the current dataset version.
        public async Task<DatasetVersionDto> GetDatasetVersionAsync()
        {
            var metadata = await _context.DatasetMetadata
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (metadata == null)
            {
                throw new InvalidOperationException(
                    "Dataset metadata was not found."
                );
            }

            return new DatasetVersionDto
            {
                Version = metadata.DatasetVersion,
                LastUpdated = metadata.UpdatedAt,
                Description = metadata.Description
            };
        }

        // Retrieves all information needed for offline use.
        public async Task<OfflineRouteDatasetDto> GetOfflineRouteDatasetAsync()
        {
            var metadata = await _context.DatasetMetadata
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (metadata == null)
            {
                throw new InvalidOperationException(
                    "Dataset metadata was not found."
                );
            }

            var dataset = new OfflineRouteDatasetDto
            {
                Version = metadata.DatasetVersion,
                LastUpdated = metadata.UpdatedAt,
                Description = metadata.Description,

                Districts = await _context.Districts
                    .AsNoTracking()
                    .Select(d => new DistrictDto
                    {
                        DistrictId = d.DistrictId,
                        DistrictName = d.DistrictName
                    })
                    .ToListAsync(),

                Places = await _context.Places
                    .AsNoTracking()
                    .Select(p => new PlaceDto
                    {
                        PlaceId = p.PlaceId,
                        PlaceName = p.PlaceName,
                        Aliases = p.Aliases,
                        DistrictId = p.DistrictId,
                        Address = p.Address,
                        Latitude = p.Latitude,
                        Longitude = p.Longitude,
                        PlaceType = p.PlaceType
                    })
                    .ToListAsync(),

                Routes = await _context.Routes
                    .AsNoTracking()
                    .Select(r => new RouteDto
                    {
                        RouteId = r.RouteId,
                        RouteName = r.RouteName,
                        TransportType = r.TransportType,
                        OriginDistrict = r.OriginDistrict,
                        DestinationDistrict = r.DestinationDistrict,
                        AvgSpeedKph = r.AvgSpeedKph,
                        BaseFare = r.BaseFare,
                        PerKmFare = r.PerKmFare,
                        FreeKm = r.FreeKm,
                        HeadwayMinutes = r.HeadwayMinutes,
                        DataStatus = r.DataStatus
                    })
                    .ToListAsync(),

                Stops = await _context.Stops
                    .AsNoTracking()
                    .Select(s => new StopDto
                    {
                        StopId = s.StopId,
                        StopName = s.StopName,
                        Aliases = s.Aliases,
                        PlaceId = s.PlaceId,
                        DistrictId = s.DistrictId,
                        Latitude = s.Latitude,
                        Longitude = s.Longitude,
                        StopType = s.StopType,
                        DataStatus = s.DataStatus
                    })
                    .ToListAsync(),

                Trips = await _context.Trips
                    .AsNoTracking()
                    .Select(t => new TripDto
                    {
                        TripId = t.TripId,
                        RouteId = t.RouteId,
                        TripHeadsign = t.TripHeadsign,
                        Direction = t.Direction,
                        ShapeId = t.ShapeId
                    })
                    .ToListAsync(),

                TripStops = await _context.TripStops
                    .AsNoTracking()
                    .Select(ts => new TripStopDto
                    {
                        TripId = ts.TripId,
                        StopSequence = ts.StopSequence,
                        StopId = ts.StopId
                    })
                    .ToListAsync(),

                RouteShapes = await _context.RouteShapes
                    .AsNoTracking()
                    .OrderBy(rs => rs.ShapeId)
                    .ThenBy(rs => rs.Sequence)
                    .Select(rs => new RouteShapeDto
                    {
                        ShapeId = rs.ShapeId,
                        Sequence = rs.Sequence,
                        Latitude = rs.Latitude,
                        Longitude = rs.Longitude
                    })
                    .ToListAsync(),

                Signages = await _context.Signages
                    .AsNoTracking()
                    .Select(s => new SignageDto
                    {
                        SignageId = s.SignageId,
                        RouteId = s.RouteId,
                        SignageText = s.SignageText,
                        Direction = s.Direction,
                        IsPrimary = s.IsPrimary,
                        DataStatus = s.DataStatus
                    })
                    .ToListAsync()
            };

            return dataset;
        }
    }
}
