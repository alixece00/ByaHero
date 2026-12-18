using System.ComponentModel.DataAnnotations;

namespace ByaHero.WebAPI.DTOs
{
    public class NavigationRequestDto
    {
        [Required]
        public string Origin { get; set; } = string.Empty;

        [Required]
        public string Destination { get; set; } = string.Empty;
    }
}