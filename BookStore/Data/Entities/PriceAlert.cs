using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class PriceAlert
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int BookId { get; set; }

    public decimal PreviousPrice { get; set; }

    public decimal CurrentPrice { get; set; }

    public decimal PriceReduction { get; set; }

    public DateTime AlertDate { get; set; }

    public bool IsRead { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
