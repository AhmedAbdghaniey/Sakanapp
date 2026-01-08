using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class PropertyMedium
{
    public int MediaId { get; set; }

    public int? PropertyId { get; set; }

    public string? MediaType { get; set; }

    public string? MediaUrl { get; set; }

    public int? SetOrder { get; set; }

    public int? UnitId { get; set; }

    public virtual Property? Property { get; set; }

    public virtual Unit? Unit { get; set; }
}
