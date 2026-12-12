using System;
using System.Collections.Generic;

namespace ByaHero.WebAPI.Models;

public partial class Place
{
    public string PlaceId { get; set; } = null!;

    public string PlaceName { get; set; } = null!;

    public string? Aliases { get; set; }

    public string DistrictId { get; set; } = null!;

    public string? Address { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? PlaceType { get; set; }

    public virtual District District { get; set; } = null!;

    public virtual ICollection<Stop> Stops { get; set; } = new List<Stop>();
}
