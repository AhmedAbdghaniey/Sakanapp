using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class Verification
{
    public int VerificationId { get; set; }

    public int? UserId { get; set; }

    public string? DocumentType { get; set; }

    public string? DocumentUrl { get; set; }

    public string? Status { get; set; }

    public string? AdminComment { get; set; }

    public virtual User? User { get; set; }
}
