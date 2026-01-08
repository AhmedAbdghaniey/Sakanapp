using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class TbMessage
{
    public int MessageId { get; set; }

    public int? ConversationId { get; set; }

    public int? SenderId { get; set; }

    public string? Content { get; set; }

    public bool? IsRead { get; set; }

    public DateTime? SentAt { get; set; }

    public virtual TbConversation? Conversation { get; set; }

    public virtual User? Sender { get; set; }
}
