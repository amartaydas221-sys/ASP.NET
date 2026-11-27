using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class AiMessage
{
    public int Id { get; set; }

    public int ConversationId { get; set; }

    public string Sender { get; set; } = null!;

    public string Content { get; set; } = null!;

    public DateTime Timestamp { get; set; }

    public virtual AiConversation Conversation { get; set; } = null!;
}
