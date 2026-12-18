namespace ByaHero.Models
{
    public class SignboardRoute
    {
        public int Id { get; set; }
        public string Signboard { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string FareEstimate { get; set; } = string.Empty;
        public List<string> MajorStops { get; set; } = new();
    }
}
