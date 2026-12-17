using System.ComponentModel.DataAnnotations;

namespace ByaHero.Models
{
    public class SignageViewModel
    {
        [Required(ErrorMessage = "Please eneter a vehicle signage.")]
        [StringLength(200)]
        public string SignageText { get; set; } = string.Empty; 

        public string? DestinationText { get; set; } 

        public bool IsFound { get; set; }

        public string Message { get; set; } = string.Empty; 

        public List<string> RouteNames { get; set; } = new(); 

        public bool IsCompatible { get; set; } 

        public string Destination { get; set; } = string.Empty; 

        public List<string> MatchingStops { get; set; } = new();
    }
}
