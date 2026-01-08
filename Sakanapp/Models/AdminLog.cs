using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class AdminLog
{
    public int LogId { get; set; }

    public int? AdminId { get; set; }

    public string? ActionType { get; set; }

    public string? TargetEntity { get; set; }

    public int? TargetId { get; set; }

    public string? Details { get; set; }

    public string? Ipaddress { get; set; }

    public DateTime? TimeStamp { get; set; }

    public virtual User? Admin { get; set; }
}
