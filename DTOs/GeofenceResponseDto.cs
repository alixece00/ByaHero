namespace ByaHero.WebAPI.DTOs
{
    public class GeofenceResponseDto
    {
        public double DistanceMeters { get; set; }

        public double RadiusMeters { get; set; }

        public bool IsInsideGeofence { get; set; }

        public bool ShouldTriggerAlarm { get; set; }

        public bool TriggerSound { get; set; }

        public bool TriggerVibration { get; set; }

        public double EstimatedTravelMinutes { get; set; }

        public DateTimeOffset EstimatedArrivalTime { get; set; }

        public DateTimeOffset? SuggestedLeaveTime { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}