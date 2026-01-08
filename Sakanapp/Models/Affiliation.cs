using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class Affiliation
{
    public int AffiliationId { get; set; }

    public int? UserId { get; set; }

    public string? OrganizationName { get; set; }

    public string? FacultyDepartment { get; set; }

    public string? IdCardImageUrl { get; set; }

    public string? Status { get; set; }

    public virtual User? User { get; set; }
}
