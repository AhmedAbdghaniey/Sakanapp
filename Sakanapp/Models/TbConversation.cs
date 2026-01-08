using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class TbConversation
{
    public int ConversationId { get; set; }

    public int? ParticipantOneId { get; set; }

    public int? ParticipantTwoId { get; set; }

    public int? PropertyId { get; set; }

    public DateTime? LastMessageAt { get; set; }

    public virtual User? ParticipantOne { get; set; }

    public virtual User? ParticipantTwo { get; set; }

    public virtual Property? Property { get; set; }

    public virtual ICollection<TbMessage> TbMessages { get; set; } = new List<TbMessage>();
}
