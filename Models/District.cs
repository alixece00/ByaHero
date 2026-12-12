using System;
using System.Collections.Generic;

namespace ByaHero.WebAPI.Models;

public partial class District
{
    public string DistrictId { get; set; } = null!;

    public string DistrictName { get; set; } = null!;

    public virtual ICollection<Place> Places { get; set; } = new List<Place>();

    public virtual ICollection<Route> RouteDestinationDistrictNavigations { get; set; } = new List<Route>();

    public virtual ICollection<Route> RouteOriginDistrictNavigations { get; set; } = new List<Route>();

    public virtual ICollection<Stop> Stops { get; set; } = new List<Stop>();
}
