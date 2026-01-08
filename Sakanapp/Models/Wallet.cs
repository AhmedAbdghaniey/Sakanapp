using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class Wallet
{
    public int WalletId { get; set; }

    public int? UserId { get; set; }

    public decimal? CurrentBalance { get; set; }

    public string? Currency { get; set; }

    public virtual ICollection<TbTransaction> TbTransactionReceiverWallets { get; set; } = new List<TbTransaction>();

    public virtual ICollection<TbTransaction> TbTransactionSenderWallets { get; set; } = new List<TbTransaction>();

    public virtual User? User { get; set; }
}
