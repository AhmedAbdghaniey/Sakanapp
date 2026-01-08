using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? FullName { get; set; }

    public string Email { get; set; } = null!;

    public int? PhoneNumber { get; set; }

    public string? PasswordHash { get; set; }

    public string? UserType { get; set; }

    public bool? IsVerified { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? LastLogin { get; set; }

    public virtual ICollection<AdminLog> AdminLogs { get; set; } = new List<AdminLog>();

    public virtual ICollection<Affiliation> Affiliations { get; set; } = new List<Affiliation>();

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<Property> Properties { get; set; } = new List<Property>();

    public virtual ICollection<TbBooking> TbBookings { get; set; } = new List<TbBooking>();

    public virtual ICollection<TbConversation> TbConversationParticipantOnes { get; set; } = new List<TbConversation>();

    public virtual ICollection<TbConversation> TbConversationParticipantTwos { get; set; } = new List<TbConversation>();

    public virtual ICollection<TbMaintenanceRequest> TbMaintenanceRequests { get; set; } = new List<TbMaintenanceRequest>();

    public virtual ICollection<TbMessage> TbMessages { get; set; } = new List<TbMessage>();

    public virtual ICollection<TbNotification> TbNotifications { get; set; } = new List<TbNotification>();

    public virtual ICollection<TbReport> TbReports { get; set; } = new List<TbReport>();

    public virtual ICollection<TbReview> TbReviews { get; set; } = new List<TbReview>();

    public virtual ICollection<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();

    public virtual ICollection<Verification> Verifications { get; set; } = new List<Verification>();

    public virtual ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
}
