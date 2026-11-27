using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities
{
    public partial class User
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Phone { get; set; }

        public string PasswordHash { get; set; } = null!;

        public string Role { get; set; } = "Student";

        public string? University { get; set; }

        public string? Department { get; set; }

        public string? StudentIdNumber { get; set; }

        public string? Semester { get; set; }

        public string? Bio { get; set; }

        public string? AvatarUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ==========================================
        // NAVIGATION PROPERTIES
        // ==========================================
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        // Navigation for Second-Hand Resales (Fixes BookStoreDbContext line 79)
        public virtual ICollection<ResaleBook> Resales { get; set; } = new List<ResaleBook>();
        public virtual ICollection<ResaleBook> ResaleBooks
        {
            get => Resales;
            set => Resales = value;
        }

        public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();

        public virtual ICollection<QuizResult> QuizResults { get; set; } = new List<QuizResult>();

        public virtual ICollection<ReadingProgress> ReadingProgresses { get; set; } = new List<ReadingProgress>();

        public virtual ICollection<StudyPlan> StudyPlans { get; set; } = new List<StudyPlan>();

        public virtual ICollection<PriceAlert> PriceAlerts { get; set; } = new List<PriceAlert>();
    }
}