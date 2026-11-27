using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Data.Entities
{
    public partial class QuizQuestion
    {
        public int Id { get; set; }

        public int QuizId { get; set; }

        public string QuestionText { get; set; } = null!;

        public string OptionA { get; set; } = null!;

        public string OptionB { get; set; } = null!;

        public string OptionC { get; set; } = null!;

        public string OptionD { get; set; } = null!;

        // Maps to the real SQL Server column: CorrectOption
        [Column("CorrectOption")]
        public string CorrectOption { get; set; } = null!;

        // [NotMapped] tells EF Core NOT to look for a column named 'CorrectAnswer' in SQL Server
        [NotMapped]
        public string CorrectAnswer
        {
            get => CorrectOption;
            set => CorrectOption = value;
        }

        public string Explanation { get; set; } = null!;

        public virtual Quiz Quiz { get; set; } = null!;
    }
}