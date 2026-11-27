using System;
using System.Collections.Generic;
using BookStore.Data.Entities;

namespace BookStore.Models
{
    // 1. Used by Views/Quiz/Index.cshtml
    public class QuizListViewModel
    {
        public List<Quiz> AvailableQuizzes { get; set; } = new List<Quiz>();
        public List<Quiz> Quizzes
        {
            get => AvailableQuizzes;
            set => AvailableQuizzes = value;
        }

        public List<QuizResult> PastResults { get; set; } = new List<QuizResult>();
        public List<string> Subjects { get; set; } = new List<string>();
        public string? SelectedSubject { get; set; }
        public string? SearchTerm { get; set; }
    }

    // 2. Used by Views/Quiz/Take.cshtml
    public class TakeQuizViewModel
    {
        public Quiz? Quiz { get; set; }
        public int QuizId { get => Quiz?.Id ?? 0; set { if (Quiz != null) Quiz.Id = value; } }
        public string Title { get => Quiz?.Title ?? string.Empty; set { if (Quiz != null) Quiz.Title = value; } }
        public string? Subject => Quiz?.Subject;
        public string? Difficulty => Quiz?.Difficulty;
        public int DurationMinutes => Quiz?.DurationMinutes ?? 15;
        public int TimeLimitMinutes => DurationMinutes;

        public List<QuizQuestion> QuestionsList { get; set; } = new List<QuizQuestion>();
        public List<QuizQuestion> Questions { get => QuestionsList; set => QuestionsList = value; }
        public Dictionary<int, string> Answers { get; set; } = new Dictionary<int, string>();
    }

    // 3. Used by Views/Quiz/Result.cshtml
    public class QuizResultViewModel
    {
        public Quiz? Quiz { get; set; }
        public int CorrectAnswers { get; set; }
        public int TotalQuestions { get; set; }
        public int Percentage { get; set; }
        public bool Passed => Percentage >= 60;
    }

    // 4. General wrapper fallback
    public class QuizViewModel
    {
        public Quiz Quiz { get; set; } = null!;
        public Dictionary<int, string> Answers { get; set; } = new Dictionary<int, string>();
    }
}