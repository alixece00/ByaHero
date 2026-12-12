using System;
using System.Collections.Generic;

namespace ByaHero.WebAPI.Models;

public partial class DatasetMetadata
{
    public string MetadataId { get; set; } = null!;

    public string DatasetVersion { get; set; } = null!;

    public DateTime? UpdatedAt { get; set; }

    public string? Description { get; set; }
}
