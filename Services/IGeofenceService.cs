using ByaHero.WebAPI.DTOs;

namespace ByaHero.WebAPI.Services
{
    public interface IGeofenceService
    {
        GeofenceResponseDto CheckGeofence(
            GeofenceRequestDto request);
    }
}