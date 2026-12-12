namespace ByaHero.WebAPI.DTOs
{
    public class DatasetVersionDto
    {
        public string Version { get; set; } = string.Empty;

        public DateTime? LastUpdated { get; set; }

        public string? Description { get; set; }
    }
}
