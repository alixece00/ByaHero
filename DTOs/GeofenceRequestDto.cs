using System.ComponentModel.DataAnnotations;

namespace ByaHero.WebAPI.DTOs
{
    public class GeofenceRequestDto
    {
        [Required]
        public double? CurrentLatitude { get; set; }

        [Required]
        public double? CurrentLongitude { get; set; }

        [Required]
        public double? DestinationLatitude { get; set; }

        [Required]
        public double? DestinationLongitude { get; set; }

        public double RadiusMeters { get; set; } = 500;

        public bool SoundEnabled { get; set; } = true;

        public bool VibrationEnabled { get; set; } = true;

        public double AverageSpeedKph { get; set; } = 15;

        public DateTimeOffset? TargetArrivalTime { get; set; }
    }
}