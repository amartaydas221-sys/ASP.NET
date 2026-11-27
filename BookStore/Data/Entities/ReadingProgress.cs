using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class ReadingProgress
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int BookId { get; set; }

    public int CurrentChapter { get; set; }

    public int TotalChapters { get; set; }

    public int ProgressPercentage { get; set; }

    public string Status { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime TargetCompletionDate { get; set; }

    public string? PersonalNotes { get; set; }

    public int TotalHoursRead { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
