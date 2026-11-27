using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Data.Entities
{
    public class Quiz
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Subject { get; set; }
        public string? Difficulty { get; set; } = "Intermediate";
        public int DurationMinutes { get; set; } = 30;

        // --- Not Mapped to SQL Server (Prevents Invalid column name errors) ---

        [NotMapped]
        public int TimeLimitMinutes
        {
            get => DurationMinutes;
            set => DurationMinutes = value;
        }

        [NotMapped]
        public string? Description { get; set; }

        [NotMapped]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // --- Navigation Properties ---

        public virtual ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();

        [NotMapped]
        public virtual ICollection<QuizQuestion> Questions
        {
            get => QuizQuestions;
            set => QuizQuestions = value;
        }
    }
}