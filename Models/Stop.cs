using System;
using System.Collections.Generic;

namespace ByaHero.WebAPI.Models;

public partial class Stop
{
    public string StopId { get; set; } = null!;

    public string StopName { get; set; } = null!;

    public string? Aliases { get; set; }

    public string? PlaceId { get; set; }

    public string DistrictId { get; set; } = null!;

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? StopType { get; set; }

    public string DataStatus { get; set; } = null!;

    public virtual District District { get; set; } = null!;

    public virtual Place? Place { get; set; }

    public virtual ICollection<TripStop> TripStops { get; set; } = new List<TripStop>();
}
