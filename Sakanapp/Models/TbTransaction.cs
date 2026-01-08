using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class TbTransaction
{
    public int TransactionId { get; set; }

    public int? SenderWalletId { get; set; }

    public int? ReceiverWalletId { get; set; }

    public int? BookingId { get; set; }

    public decimal? Amount { get; set; }

    public string? TransactionType { get; set; }

    public string? Status { get; set; }

    public DateTime? TransactionDate { get; set; }

    public virtual TbBooking? Booking { get; set; }

    public virtual Wallet? ReceiverWallet { get; set; }

    public virtual Wallet? SenderWallet { get; set; }
}
