using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class TbLeaseContract
{
    public int ContractId { get; set; }

    public int? BookingId { get; set; }

    public string? ContractText { get; set; }

    public string? OwnerSignature { get; set; }

    public string? TenantSignature { get; set; }

    public DateTime? SignedDate { get; set; }

    public string? ContractPdfUrl { get; set; }

    public virtual TbBooking? Booking { get; set; }
}
