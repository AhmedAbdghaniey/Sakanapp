using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class TbCoupon
{
    public int CouponId { get; set; }

    public string? Code { get; set; }

    public decimal? Value { get; set; }

    public int? UserCount { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<TbBooking> TbBookings { get; set; } = new List<TbBooking>();
}
