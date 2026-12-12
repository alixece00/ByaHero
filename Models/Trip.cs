using System;
using System.Collections.Generic;

namespace ByaHero.WebAPI.Models;

public partial class Trip
{
    public string TripId { get; set; } = null!;

    public string RouteId { get; set; } = null!;

    public string? TripHeadsign { get; set; }

    public string Direction { get; set; } = null!;

    public string? ShapeId { get; set; }

    public virtual Route Route { get; set; } = null!;

    public virtual ICollection<TripStop> TripStops { get; set; } = new List<TripStop>();
}
