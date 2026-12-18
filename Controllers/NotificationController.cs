using Microsoft.AspNetCore.Mvc;
using ByaHero.WebAPI.DTOs;
using ByaHero.WebAPI.Services;

namespace ByaHero.WebAPI.Controllers
{
    [ApiController]
    [Route("api/notification")]
    public class NotificationController : ControllerBase
    {
        private readonly IGeofenceService _geofenceService;

        public NotificationController(
            IGeofenceService geofenceService)
        {
            _geofenceService = geofenceService;
        }

        [HttpPost("check-geofence")]
        public ActionResult<GeofenceResponseDto> CheckGeofence(
            [FromBody] GeofenceRequestDto request)
        {
            try
            {
                var result = _geofenceService.CheckGeofence(request);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}