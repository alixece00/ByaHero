using System.ComponentModel.DataAnnotations;
using ByaHero.DTOs;

namespace ByaHero.Models
{
    public class NavigationViewModel
    {
        [Required(ErrorMessage = "Please enter your starting location.")]
        public string Origin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your destination.")]
        public string Destination { get; set; } = string.Empty;

        public bool IsFound { get; set; }

        public string Message { get; set; } = string.Empty;

        public List<NavigationOptionDto> Routes { get; set; } = new();
    }
}
