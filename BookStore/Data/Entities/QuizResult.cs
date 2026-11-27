using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class QuizResult
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int QuizId { get; set; }

    public int TotalQuestions { get; set; }

    public int CorrectAnswers { get; set; }

    public double ScorePercentage { get; set; }

    public string WeakTopics { get; set; } = null!;

    public DateTime CompletedAt { get; set; }

    public virtual Quiz Quiz { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
