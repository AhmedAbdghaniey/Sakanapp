using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class TbMaintenanceRequest
{
    public int RequestId { get; set; }

    public int? PropertyId { get; set; }

    public int? TenantId { get; set; }

    public string? IssueCategory { get; set; }

    public string? Description { get; set; }

    public string? Priority { get; set; }

    public string? Status { get; set; }

    public string? PhotoEvidenceUrl { get; set; }

    public virtual Property? Property { get; set; }

    public virtual User? Tenant { get; set; }
}
