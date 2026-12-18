using ByaHero.WebAPI.DTOs;

namespace ByaHero.WebAPI.Services
{
    public class GeofenceService : IGeofenceService
    {
        public GeofenceResponseDto CheckGeofence(
            GeofenceRequestDto request)
        {
            if (!request.CurrentLatitude.HasValue ||
                !request.CurrentLongitude.HasValue ||
                !request.DestinationLatitude.HasValue ||
                !request.DestinationLongitude.HasValue)
            {
                throw new ArgumentException(
                    "All location coordinates are required.");
            }

            double currentLat = request.CurrentLatitude.Value;
            double currentLon = request.CurrentLongitude.Value;
            double destinationLat = request.DestinationLatitude.Value;
            double destinationLon = request.DestinationLongitude.Value;

            if (!GeoDistance.IsValidCoordinate(currentLat, currentLon) ||
                !GeoDistance.IsValidCoordinate(destinationLat, destinationLon))
            {
                throw new ArgumentException(
                    "Invalid location coordinates.");
            }

            double[] allowedRadii = { 200, 500, 1000, 2000 };

            if (!allowedRadii.Contains(request.RadiusMeters))
            {
                throw new ArgumentException(
                    "Radius must be 200, 500, 1000, or 2000 meters.");
            }

            if (!double.IsFinite(request.AverageSpeedKph) ||
                request.AverageSpeedKph < 1 ||
                request.AverageSpeedKph > 120)
            {
                throw new ArgumentException(
                    "Average speed must be between 1 and 120 km/h.");
            }

            if (!request.SoundEnabled && !request.VibrationEnabled)
            {
                throw new ArgumentException(
                    "Select sound, vibration, or both.");
            }

            double distance = GeoDistance.CalculateMeters(
                currentLat,
                currentLon,
                destinationLat,
                destinationLon);

            bool isInside = distance <= request.RadiusMeters;

            double travelMinutes =
                (distance / 1000.0) /
                request.AverageSpeedKph * 60;

            DateTimeOffset now = DateTimeOffset.UtcNow;

            DateTimeOffset estimatedArrival =
                now.AddMinutes(travelMinutes);

            DateTimeOffset? suggestedLeaveTime = null;

            if (request.TargetArrivalTime.HasValue)
            {
                suggestedLeaveTime =
                    request.TargetArrivalTime.Value
                        .AddMinutes(-travelMinutes);
            }

            return new GeofenceResponseDto
            {
                DistanceMeters = Math.Round(distance, 2),
                RadiusMeters = request.RadiusMeters,
                IsInsideGeofence = isInside,
                ShouldTriggerAlarm = isInside,
                TriggerSound = isInside && request.SoundEnabled,
                TriggerVibration = isInside && request.VibrationEnabled,
                EstimatedTravelMinutes = Math.Round(travelMinutes, 2),
                EstimatedArrivalTime = estimatedArrival,
                SuggestedLeaveTime = suggestedLeaveTime,
                Message = isInside
                    ? "You are approaching your destination!"
                    : "You are still outside the destination geofence."
            };
        }
    }
}