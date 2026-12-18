using ByaHero.Data;
using ByaHero.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ByaHero.Controllers
{
    public class OfflineController(ByaHeroDbContext context) : Controller
    {
        // retrieves the current version and update information of the offline dataset.
        public async Task<IActionResult> Version()
        {
            var metadata = await context.DatasetMetadata
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (metadata is null)
            {
                return NotFound(new
                {
                    message = "Dataset metadata was not found."
                });
            }

            return Json(new
            {
                version = metadata.DatasetVersion,
                lastUpdated = metadata.UpdatedAt,
                description = metadata.Description
            });
        }

        // retrieves the complete dataset needed for offline use
        public async Task<IActionResult> DownloadDataset()
        {
            var metadata = await context.DatasetMetadata
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (metadata is null)
            {
                return NotFound(new
                {
                    message = "Dataset metadata was not found."
                });
            }

            // creates an OfflineModel containing the dataset metadata and database records.
            var dataset = new OfflineModel
            {
                Version = metadata.DatasetVersion,
                LastUpdated = metadata.UpdatedAt,
                Description = metadata.Description,

                // retrieves all districts.
                Districts = await context.Districts
                    .AsNoTracking()
                    .Select(d => new District
                    {
                        DistrictId = d.DistrictId,
                        DistrictName = d.DistrictName
                    })
                    .ToListAsync(),

                // retrieves places and their location information
                Places = await context.Places
                    .AsNoTracking()
                    .Select(p => new Place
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

                // retrieves public transportation routes
                Routes = await context.Routes
                    .AsNoTracking()
                    .Select(r => new ByaHero.Models.Route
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

                // retrieves all stops
                Stops = await context.Stops
                    .AsNoTracking()
                    .Select(s => new Stop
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

                // retrieves trips associated with routes
                Trips = await context.Trips
                    .AsNoTracking()
                    .Select(t => new Trip
                    {
                        TripId = t.TripId,
                        RouteId = t.RouteId,
                        TripHeadsign = t.TripHeadsign,
                        Direction = t.Direction,
                        ShapeId = t.ShapeId
                    })
                    .ToListAsync(),

                // retrieves the stops belonging to each trip
                TripStops = await context.TripStops
                    .AsNoTracking()
                    .Select(ts => new TripStop
                    {
                        TripId = ts.TripId,
                        StopSequence = ts.StopSequence,
                        StopId = ts.StopId
                    })
                    .ToListAsync(),

                // retrieves route shape coordinates in their correct sequence
                RouteShapes = await context.RouteShapes
                    .AsNoTracking()
                    .OrderBy(rs => rs.ShapeId)
                    .ThenBy(rs => rs.Sequence)
                    .Select(rs => new RouteShape
                    {
                        ShapeId = rs.ShapeId,
                        Sequence = rs.Sequence,
                        Latitude = rs.Latitude,
                        Longitude = rs.Longitude
                    })
                    .ToListAsync(),

                // retrieves vehicle signages associated with routes
                Signages = await context.Signages
                    .AsNoTracking()
                    .Select(s => new Signage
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

            return Json(dataset); // returns the populated OfflineModel as JSON
        }
    }
}
