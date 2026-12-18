using ByaHero.Data;
using ByaHero.DTOs;
using ByaHero.Models;
using ByaHero.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ByaHero.Controllers
{
    public class NotificationController(
        IGeofenceService geofenceService,
        ByaHeroDbContext context) : Controller
    {
        [HttpGet]
        public IActionResult Index(string? destination)
        {
            return View("~/Views/Alarm/Index.cshtml",
                new AlarmViewModel
                {
                    Destination = destination ?? string.Empty
                });
        }

        [HttpGet]
        public async Task<IActionResult> GetDestinationCoordinates(string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
            {
                return BadRequest(new
                {
                    message = "Please enter a destination."
                });
            }

            var stop = await context.Stops
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    (s.StopName == destination ||
                     (s.Aliases != null && s.Aliases.Contains(destination))) &&
                    s.Latitude != null &&
                    s.Longitude != null);

            if (stop == null)
            {
                return NotFound(new
                {
                    message = "We couldn't find that destination in the available stops."
                });
            }

            return Json(new
            {
                latitude = stop.Latitude,
                longitude = stop.Longitude,
                name = stop.StopName
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckGeofence(AlarmViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Message =
                    "Please allow location access and provide a valid destination.";

                return View("~/Views/Alarm/Index.cshtml", model);
            }

            try
            {
                var request = new GeofenceRequestDto
                {
                    CurrentLatitude = model.CurrentLatitude,
                    CurrentLongitude = model.CurrentLongitude,
                    DestinationLatitude = model.DestinationLatitude,
                    DestinationLongitude = model.DestinationLongitude,
                    RadiusMeters = model.RadiusMeters,
                    SoundEnabled = model.SoundEnabled,
                    VibrationEnabled = model.VibrationEnabled,
                    AverageSpeedKph = model.AverageSpeedKph,
                    TargetArrivalTime = model.TargetArrivalTime
                };

                model.Result = geofenceService.CheckGeofence(request);
                model.Message = model.Result.Message;
            }
            catch (ArgumentException ex)
            {
                model.Message = ex.Message;
            }

            return View("~/Views/Alarm/Index.cshtml", model);
        }
    }
}
