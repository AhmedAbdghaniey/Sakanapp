using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class TbReview
{
    public int ReviewId { get; set; }

    public int? BookingId { get; set; }

    public int? ReviewerId { get; set; }

    public int? TargetId { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TbBooking? Booking { get; set; }

    public virtual User? Reviewer { get; set; }
}
