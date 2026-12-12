
namespace ByaHero.WebAPI.DTOs
{
    public class RouteShapeDto
    {
        public string ShapeId { get; set; } = string.Empty;

        public int Sequence { get; set; }

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }
    }
}
