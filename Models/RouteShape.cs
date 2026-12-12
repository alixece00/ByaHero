using System;
using System.Collections.Generic;

namespace ByaHero.WebAPI.Models;

public partial class RouteShape
{
    public string ShapeId { get; set; } = null!;

    public int Sequence { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }
}
