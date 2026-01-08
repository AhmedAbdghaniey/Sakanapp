using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class PropertyAmenity
{
    public int Id { get; set; }

    public int? PropertyId { get; set; }

    public int? AmenityId { get; set; }

    public int? UnitId { get; set; }

    public virtual Amenity? Amenity { get; set; }

    public virtual Property? Property { get; set; }

    public virtual Unit? Unit { get; set; }
}
