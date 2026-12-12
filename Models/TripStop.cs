using System;
using System.Collections.Generic;

namespace ByaHero.WebAPI.Models;

public partial class TripStop
{
    public string TripId { get; set; } = null!;

    public int StopSequence { get; set; }

    public string StopId { get; set; } = null!;

    public virtual Stop Stop { get; set; } = null!;

    public virtual Trip Trip { get; set; } = null!;
}
