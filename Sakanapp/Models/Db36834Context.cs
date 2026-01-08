using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Sakanapp.Models;

public partial class Db36834Context : DbContext
{
    public Db36834Context()
    {
    }

    public Db36834Context(DbContextOptions<Db36834Context> options)
        : base(options)
    {
    }

    public virtual DbSet<AdminLog> AdminLogs { get; set; }

    public virtual DbSet<Affiliation> Affiliations { get; set; }

    public virtual DbSet<Amenity> Amenities { get; set; }

    public virtual DbSet<Favorite> Favorites { get; set; }

    public virtual DbSet<Property> Properties { get; set; }

    public virtual DbSet<PropertyAmenity> PropertyAmenities { get; set; }

    public virtual DbSet<PropertyMedium> PropertyMedia { get; set; }

    public virtual DbSet<TbBooking> TbBookings { get; set; }

    public virtual DbSet<TbConversation> TbConversations { get; set; }

    public virtual DbSet<TbCoupon> TbCoupons { get; set; }

    public virtual DbSet<TbLeaseContract> TbLeaseContracts { get; set; }

    public virtual DbSet<TbMaintenanceRequest> TbMaintenanceRequests { get; set; }

    public virtual DbSet<TbMessage> TbMessages { get; set; }

    public virtual DbSet<TbNotification> TbNotifications { get; set; }

    public virtual DbSet<TbReport> TbReports { get; set; }

    public virtual DbSet<TbReview> TbReviews { get; set; }

    public virtual DbSet<TbTransaction> TbTransactions { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserProfile> UserProfiles { get; set; }

    public virtual DbSet<Verification> Verifications { get; set; }

    public virtual DbSet<Wallet> Wallets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=db36834.public.databaseasp.net;Database=db36834;User Id=db36834;Password=Depi_Project2026;Encrypt=False;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__AdminLog__5E5499A8BF2466D8");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.ActionType).HasMaxLength(50);
            entity.Property(e => e.AdminId).HasColumnName("AdminID");
            entity.Property(e => e.Ipaddress)
                .HasMaxLength(50)
                .HasColumnName("IPAddress");
            entity.Property(e => e.TargetEntity).HasMaxLength(50);
            entity.Property(e => e.TargetId).HasColumnName("TargetID");
            entity.Property(e => e.TimeStamp).HasColumnType("datetime");

            entity.HasOne(d => d.Admin).WithMany(p => p.AdminLogs)
                .HasForeignKey(d => d.AdminId)
                .HasConstraintName("FK__AdminLogs__Admin__0E6E26BF");
        });

        modelBuilder.Entity<Affiliation>(entity =>
        {
            entity.HasKey(e => e.AffiliationId).HasName("PK__Affiliat__F3758AED59361B5E");

            entity.Property(e => e.AffiliationId).HasColumnName("AffiliationID");
            entity.Property(e => e.FacultyDepartment)
                .HasMaxLength(100)
                .HasColumnName("Faculty_Department");
            entity.Property(e => e.IdCardImageUrl).HasColumnName("ID_Card_ImageURL");
            entity.Property(e => e.OrganizationName).HasMaxLength(60);
            entity.Property(e => e.Status).HasMaxLength(80);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Affiliations)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Affiliati__UserI__08B54D69");
        });

        modelBuilder.Entity<Amenity>(entity =>
        {
            entity.HasKey(e => e.AmenityId).HasName("PK__Amenitie__842AF52B85EA65ED");

            entity.Property(e => e.AmenityId)
                .ValueGeneratedNever()
                .HasColumnName("AmenityID");
            entity.Property(e => e.IconUrl).HasColumnName("IconURL");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(e => e.FavouriteId).HasName("PK__Favorite__5944B57AC7C51141");

            entity.Property(e => e.FavouriteId)
                .ValueGeneratedNever()
                .HasColumnName("FavouriteID");
            entity.Property(e => e.AddedAt).HasColumnType("datetime");
            entity.Property(e => e.PropertyId).HasColumnName("PropertyID");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Property).WithMany(p => p.Favorites)
                .HasForeignKey(d => d.PropertyId)
                .HasConstraintName("FK__Favorites__Prope__656C112C");

            entity.HasOne(d => d.User).WithMany(p => p.Favorites)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_UsersFavorites");
        });

        modelBuilder.Entity<Property>(entity =>
        {
            entity.HasKey(e => e.PropertyId).HasName("PK__Properti__70C9A75553A1AC4E");

            entity.Property(e => e.PropertyId)
                .ValueGeneratedNever()
                .HasColumnName("PropertyID");
            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .HasColumnName("address");
            entity.Property(e => e.CancellationPolicy).HasMaxLength(20);
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .HasColumnName("city");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.GenderAllowed).HasMaxLength(20);
            entity.Property(e => e.Latitude)
                .HasColumnType("decimal(9, 6)")
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasColumnType("decimal(9, 6)")
                .HasColumnName("longitude");
            entity.Property(e => e.OwnerId).HasColumnName("OwnerID");
            entity.Property(e => e.PropertyType).HasMaxLength(50);
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .HasColumnName("title");

            entity.HasOne(d => d.Owner).WithMany(p => p.Properties)
                .HasForeignKey(d => d.OwnerId)
                .HasConstraintName("fk_UsersProperties");
        });

        modelBuilder.Entity<PropertyAmenity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Property__3214EC27C16BD841");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.AmenityId).HasColumnName("AmenityID");
            entity.Property(e => e.PropertyId).HasColumnName("PropertyID");
            entity.Property(e => e.UnitId).HasColumnName("UnitID");

            entity.HasOne(d => d.Amenity).WithMany(p => p.PropertyAmenities)
                .HasForeignKey(d => d.AmenityId)
                .HasConstraintName("FK__PropertyA__Ameni__628FA481");

            entity.HasOne(d => d.Property).WithMany(p => p.PropertyAmenities)
                .HasForeignKey(d => d.PropertyId)
                .HasConstraintName("FK__PropertyA__Prope__619B8048");

            entity.HasOne(d => d.Unit).WithMany(p => p.PropertyAmenities)
                .HasForeignKey(d => d.UnitId)
                .HasConstraintName("FK_PropertyAmenities_Units");
        });

        modelBuilder.Entity<PropertyMedium>(entity =>
        {
            entity.HasKey(e => e.MediaId).HasName("PK__Property__B2C2B5AFCD1FA04E");

            entity.Property(e => e.MediaId)
                .ValueGeneratedNever()
                .HasColumnName("MediaID");
            entity.Property(e => e.MediaType).HasMaxLength(50);
            entity.Property(e => e.MediaUrl).HasColumnName("MediaURL");
            entity.Property(e => e.PropertyId).HasColumnName("PropertyID");
            entity.Property(e => e.UnitId).HasColumnName("UnitID");

            entity.HasOne(d => d.Property).WithMany(p => p.PropertyMedia)
                .HasForeignKey(d => d.PropertyId)
                .HasConstraintName("FK__PropertyM__Prope__59063A47");

            entity.HasOne(d => d.Unit).WithMany(p => p.PropertyMedia)
                .HasForeignKey(d => d.UnitId)
                .HasConstraintName("FK_PropertyMedia_Units");
        });

        modelBuilder.Entity<TbBooking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("PK__tb_Booki__73951ACD47D1BAF6");

            entity.ToTable("tb_Bookings");

            entity.Property(e => e.BookingId).HasColumnName("BookingID");
            entity.Property(e => e.CancellationReason).HasMaxLength(255);
            entity.Property(e => e.CheckInDate).HasColumnType("datetime");
            entity.Property(e => e.CheckOutDate).HasColumnType("datetime");
            entity.Property(e => e.CouponId).HasColumnName("CouponID");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.PaymentStatus).HasMaxLength(50);
            entity.Property(e => e.ServiceFee).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.TenantId).HasColumnName("TenantID");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitId).HasColumnName("UnitID");

            entity.HasOne(d => d.Coupon).WithMany(p => p.TbBookings)
                .HasForeignKey(d => d.CouponId)
                .HasConstraintName("FK_Bookings_Coupons");

            entity.HasOne(d => d.Tenant).WithMany(p => p.TbBookings)
                .HasForeignKey(d => d.TenantId)
                .HasConstraintName("FK_Bookings_Users");

            entity.HasOne(d => d.Unit).WithMany(p => p.TbBookings)
                .HasForeignKey(d => d.UnitId)
                .HasConstraintName("FK_Bookings_Units");
        });

        modelBuilder.Entity<TbConversation>(entity =>
        {
            entity.HasKey(e => e.ConversationId).HasName("PK__tb_Conve__C050D897F387AA59");

            entity.ToTable("tb_Conversations");

            entity.Property(e => e.ConversationId).HasColumnName("ConversationID");
            entity.Property(e => e.LastMessageAt).HasColumnType("datetime");
            entity.Property(e => e.ParticipantOneId).HasColumnName("ParticipantOneID");
            entity.Property(e => e.ParticipantTwoId).HasColumnName("ParticipantTwoID");
            entity.Property(e => e.PropertyId).HasColumnName("PropertyID");

            entity.HasOne(d => d.ParticipantOne).WithMany(p => p.TbConversationParticipantOnes)
                .HasForeignKey(d => d.ParticipantOneId)
                .HasConstraintName("FK_Conversations_UserOne");

            entity.HasOne(d => d.ParticipantTwo).WithMany(p => p.TbConversationParticipantTwos)
                .HasForeignKey(d => d.ParticipantTwoId)
                .HasConstraintName("FK_Conversations_UserTwo");

            entity.HasOne(d => d.Property).WithMany(p => p.TbConversations)
                .HasForeignKey(d => d.PropertyId)
                .HasConstraintName("FK_Conversations_Properties");
        });

        modelBuilder.Entity<TbCoupon>(entity =>
        {
            entity.HasKey(e => e.CouponId).HasName("PK__tb_Coupo__384AF1DABE859277");

            entity.ToTable("tb_Coupons");

            entity.HasIndex(e => e.Code, "UQ__tb_Coupo__A25C5AA7952ED797").IsUnique();

            entity.Property(e => e.CouponId).HasColumnName("CouponID");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.ExpiryDate).HasColumnType("datetime");
            entity.Property(e => e.Value)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("value");
        });

        modelBuilder.Entity<TbLeaseContract>(entity =>
        {
            entity.HasKey(e => e.ContractId).HasName("PK__tb_Lease__C90D3409BEE97045");

            entity.ToTable("tb_LeaseContracts");

            entity.Property(e => e.ContractId).HasColumnName("ContractID");
            entity.Property(e => e.BookingId).HasColumnName("BookingID");
            entity.Property(e => e.ContractPdfUrl)
                .HasMaxLength(1)
                .HasColumnName("ContractPDF_URL");
            entity.Property(e => e.SignedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Booking).WithMany(p => p.TbLeaseContracts)
                .HasForeignKey(d => d.BookingId)
                .HasConstraintName("FK_LeaseContracts_Bookings");
        });

        modelBuilder.Entity<TbMaintenanceRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__tb_Maint__33A8519AA5C6BC34");

            entity.ToTable("tb_MaintenanceRequests");

            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.IssueCategory).HasMaxLength(50);
            entity.Property(e => e.PhotoEvidenceUrl).HasColumnName("PhotoEvidence_URL");
            entity.Property(e => e.Priority).HasMaxLength(20);
            entity.Property(e => e.PropertyId).HasColumnName("PropertyID");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TenantId).HasColumnName("TenantID");

            entity.HasOne(d => d.Property).WithMany(p => p.TbMaintenanceRequests)
                .HasForeignKey(d => d.PropertyId)
                .HasConstraintName("FK_Maintenance_Properties");

            entity.HasOne(d => d.Tenant).WithMany(p => p.TbMaintenanceRequests)
                .HasForeignKey(d => d.TenantId)
                .HasConstraintName("FK_Maintenance_Users");
        });

        modelBuilder.Entity<TbMessage>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__tb_Messa__C87C037CD7DB892B");

            entity.ToTable("tb_Messages");

            entity.Property(e => e.MessageId).HasColumnName("MessageID");
            entity.Property(e => e.ConversationId).HasColumnName("ConversationID");
            entity.Property(e => e.SenderId).HasColumnName("SenderID");
            entity.Property(e => e.SentAt).HasColumnType("datetime");

            entity.HasOne(d => d.Conversation).WithMany(p => p.TbMessages)
                .HasForeignKey(d => d.ConversationId)
                .HasConstraintName("FK_Messages_Conversations");

            entity.HasOne(d => d.Sender).WithMany(p => p.TbMessages)
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("FK_Messages_Users");
        });

        modelBuilder.Entity<TbNotification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__tb_Notif__20CF2E324B2B9AC1");

            entity.ToTable("tb_Notifications");

            entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.MessageContent).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(100);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.TbNotifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Notifications_Users");
        });

        modelBuilder.Entity<TbReport>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__tb_Repor__D5BD48E56EFF170F");

            entity.ToTable("tb_Reports");

            entity.Property(e => e.ReportId).HasColumnName("ReportID");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Reason).HasMaxLength(100);
            entity.Property(e => e.ReporterId).HasColumnName("ReporterID");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.TargetId).HasColumnName("TargetID");
            entity.Property(e => e.TargetType).HasMaxLength(50);

            entity.HasOne(d => d.Reporter).WithMany(p => p.TbReports)
                .HasForeignKey(d => d.ReporterId)
                .HasConstraintName("FK_Reports_Users");
        });

        modelBuilder.Entity<TbReview>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__tb_Revie__74BC79AE1A31BEEB");

            entity.ToTable("tb_Reviews");

            entity.Property(e => e.ReviewId).HasColumnName("ReviewID");
            entity.Property(e => e.BookingId).HasColumnName("BookingID");
            entity.Property(e => e.Comment).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ReviewerId).HasColumnName("ReviewerID");
            entity.Property(e => e.TargetId).HasColumnName("TargetID");

            entity.HasOne(d => d.Booking).WithMany(p => p.TbReviews)
                .HasForeignKey(d => d.BookingId)
                .HasConstraintName("FK_Reviews_Bookings");

            entity.HasOne(d => d.Reviewer).WithMany(p => p.TbReviews)
                .HasForeignKey(d => d.ReviewerId)
                .HasConstraintName("FK_Reviews_Users");
        });

        modelBuilder.Entity<TbTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__tb_Trans__55433A4B4AB07B05");

            entity.ToTable("tb_Transactions");

            entity.Property(e => e.TransactionId).HasColumnName("TransactionID");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BookingId).HasColumnName("BookingID");
            entity.Property(e => e.ReceiverWalletId).HasColumnName("ReceiverWalletID");
            entity.Property(e => e.SenderWalletId).HasColumnName("SenderWalletID");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            entity.Property(e => e.TransactionType).HasMaxLength(50);

            entity.HasOne(d => d.Booking).WithMany(p => p.TbTransactions)
                .HasForeignKey(d => d.BookingId)
                .HasConstraintName("FK_Transactions_Bookings");

            entity.HasOne(d => d.ReceiverWallet).WithMany(p => p.TbTransactionReceiverWallets)
                .HasForeignKey(d => d.ReceiverWalletId)
                .HasConstraintName("FK_Transactions_ReceiverWallet");

            entity.HasOne(d => d.SenderWallet).WithMany(p => p.TbTransactionSenderWallets)
                .HasForeignKey(d => d.SenderWalletId)
                .HasConstraintName("FK_Transactions_SenderWallet");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.UnitId).HasName("PK__Units__44F5EC95EA748D54");

            entity.Property(e => e.UnitId)
                .ValueGeneratedNever()
                .HasColumnName("UnitID");
            entity.Property(e => e.BasePrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DepositeAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PropertyId).HasColumnName("PropertyID");
            entity.Property(e => e.UnitType).HasMaxLength(30);

            entity.HasOne(d => d.Property).WithMany(p => p.Units)
                .HasForeignKey(d => d.PropertyId)
                .HasConstraintName("FK__Units__PropertyI__5629CD9C");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC202757E7");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D1053463AA9C8E").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(60);
            entity.Property(e => e.LastLogin).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(200);
            entity.Property(e => e.UserType).HasMaxLength(100);
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.ProfileId).HasName("PK__UserProf__290C88841121CBC2");

            entity.ToTable("UserProfile");

            entity.Property(e => e.ProfileId).HasColumnName("ProfileID");
            entity.Property(e => e.Bio).HasMaxLength(300);
            entity.Property(e => e.CleanlinessLevel).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.SleepSchedule).HasMaxLength(50);
            entity.Property(e => e.SmokingHabit).HasMaxLength(50);
            entity.Property(e => e.UniversityJob).HasMaxLength(80);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.UserProfiles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__UserProfi__UserI__02FC7413");
        });

        modelBuilder.Entity<Verification>(entity =>
        {
            entity.HasKey(e => e.VerificationId).HasName("PK__Verifica__306D4927C66E716F");

            entity.Property(e => e.VerificationId).HasColumnName("VerificationID");
            entity.Property(e => e.AdminComment).HasMaxLength(70);
            entity.Property(e => e.DocumentType).HasMaxLength(50);
            entity.Property(e => e.DocumentUrl).HasColumnName("DocumentURL");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Verifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Verificat__Admin__05D8E0BE");
        });

        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.HasKey(e => e.WalletId).HasName("PK__Wallets__84D4F92EB029864E");

            entity.Property(e => e.WalletId).HasColumnName("WalletID");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasColumnName("currency");
            entity.Property(e => e.CurrentBalance).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Wallets)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Wallets__UserID__0B91BA14");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
