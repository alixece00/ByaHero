
using ByaHero.DTOs;

namespace ByaHero.Services
{
    public interface IGeofenceService
    {
        GeofenceResponseDto CheckGeofence(
            GeofenceRequestDto request);
    }
}
