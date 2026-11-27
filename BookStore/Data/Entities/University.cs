using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class University
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string ShortCode { get; set; } = null!;

    public string Location { get; set; } = null!;
}
