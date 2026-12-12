using System;
using System.Collections.Generic;

namespace ByaHero.WebAPI.Models;

public partial class Route
{
    public string RouteId { get; set; } = null!;

    public string RouteName { get; set; } = null!;

    public string TransportType { get; set; } = null!;

    public string? OriginDistrict { get; set; }

    public string? DestinationDistrict { get; set; }

    public decimal? AvgSpeedKph { get; set; }

    public decimal? BaseFare { get; set; }

    public decimal? PerKmFare { get; set; }

    public decimal? FreeKm { get; set; }

    public int? HeadwayMinutes { get; set; }

    public string DataStatus { get; set; } = null!;

    public virtual District? DestinationDistrictNavigation { get; set; }

    public virtual District? OriginDistrictNavigation { get; set; }

    public virtual ICollection<Signage> Signages { get; set; } = new List<Signage>();

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
