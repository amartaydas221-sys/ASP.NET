using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class CourseBook
{
    public int Id { get; set; }

    public int CourseId { get; set; }

    public int BookId { get; set; }

    public string RecommendationType { get; set; } = null!;

    public string ReasonForRecommendation { get; set; } = null!;

    public string TopicCoverage { get; set; } = null!;

    public virtual Book Book { get; set; } = null!;

    public virtual Course Course { get; set; } = null!;
}
