using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class TbBooking
{
    public int BookingId { get; set; }

    public int? UnitId { get; set; }

    public int? TenantId { get; set; }

    public DateTime? CheckInDate { get; set; }

    public DateTime? CheckOutDate { get; set; }

    public decimal? TotalPrice { get; set; }

    public decimal? ServiceFee { get; set; }

    public string? Status { get; set; }

    public string? PaymentStatus { get; set; }

    public string CancellationReason { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public int? CouponId { get; set; }

    public virtual TbCoupon? Coupon { get; set; }

    public virtual ICollection<TbLeaseContract> TbLeaseContracts { get; set; } = new List<TbLeaseContract>();

    public virtual ICollection<TbReview> TbReviews { get; set; } = new List<TbReview>();

    public virtual ICollection<TbTransaction> TbTransactions { get; set; } = new List<TbTransaction>();

    public virtual User? Tenant { get; set; }

    public virtual Unit? Unit { get; set; }
}
