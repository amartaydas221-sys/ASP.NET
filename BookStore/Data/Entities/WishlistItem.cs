using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class WishlistItem
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int BookId { get; set; }

    public decimal DesiredPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
