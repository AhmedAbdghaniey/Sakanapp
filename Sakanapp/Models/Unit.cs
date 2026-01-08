using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class Unit
{
    public int UnitId { get; set; }

    public int? PropertyId { get; set; }

    public int? UnitNumber { get; set; }

    public string? UnitType { get; set; }

    public decimal? BasePrice { get; set; }

    public decimal? DepositeAmount { get; set; }

    public int? MaxTenant { get; set; }

    public int? BedCount { get; set; }

    public int? BathroomCount { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual Property? Property { get; set; }

    public virtual ICollection<PropertyAmenity> PropertyAmenities { get; set; } = new List<PropertyAmenity>();

    public virtual ICollection<PropertyMedium> PropertyMedia { get; set; } = new List<PropertyMedium>();

    public virtual ICollection<TbBooking> TbBookings { get; set; } = new List<TbBooking>();
}
