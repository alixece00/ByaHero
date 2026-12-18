using System.ComponentModel.DataAnnotations;
using ByaHero.DTOs;

namespace ByaHero.Models
{
    public class AlarmViewModel
    {
        public string Destination { get; set; } = string.Empty;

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

        public GeofenceResponseDto? Result { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
