using System;
using System.Collections.Generic;

namespace ByaHero.WebAPI.Models;

public partial class Signage
{
    public string SignageId { get; set; } = null!;

    public string RouteId { get; set; } = null!;

    public string SignageText { get; set; } = null!;

    public string Direction { get; set; } = null!;

    public bool IsPrimary { get; set; }

    public string DataStatus { get; set; } = null!;

    public virtual Route Route { get; set; } = null!;
}
