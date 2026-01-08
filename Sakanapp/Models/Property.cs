using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class Property
{
    public int PropertyId { get; set; }

    public int? OwnerId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? City { get; set; }

    public string? Address { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public int? BuildingNumber { get; set; }

    public int? FloorNumber { get; set; }

    public string? PropertyType { get; set; }

    public string? GenderAllowed { get; set; }

    public string? CancellationPolicy { get; set; }

    public string? HouseRole { get; set; }

    public bool? IsVerified { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual User? Owner { get; set; }

    public virtual ICollection<PropertyAmenity> PropertyAmenities { get; set; } = new List<PropertyAmenity>();

    public virtual ICollection<PropertyMedium> PropertyMedia { get; set; } = new List<PropertyMedium>();

    public virtual ICollection<TbConversation> TbConversations { get; set; } = new List<TbConversation>();

    public virtual ICollection<TbMaintenanceRequest> TbMaintenanceRequests { get; set; } = new List<TbMaintenanceRequest>();

    public virtual ICollection<Unit> Units { get; set; } = new List<Unit>();
}
