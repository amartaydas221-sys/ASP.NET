using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Data.Entities;

public partial class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public string Edition { get; set; } = string.Empty;

    public string Publisher { get; set; } = string.Empty;

    public string Isbn { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal OriginalPrice { get; set; }

    public double Rating { get; set; } = 4.5;

    public bool IsAvailable { get; set; } = true;

    public int Stock { get; set; } = 10;

    public string CoverImageUrl { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // --- Not Mapped to SQL Server (Prevents "Invalid column name" errors) ---

    [NotMapped]
    public string Subject
    {
        get => Category;
        set => Category = value;
    }

    [NotMapped]
    public string DifficultyLevel { get; set; } = "Intermediate";

    [NotMapped]
    public string TopicsCovered { get; set; } = string.Empty;

    [NotMapped]
    public int ReviewCount { get; set; } = 0;

    // --- Navigation Properties ---

    public virtual ICollection<CourseBook> CourseBooks { get; set; } = new List<CourseBook>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<PriceAlert> PriceAlerts { get; set; } = new List<PriceAlert>();

    public virtual ICollection<ReadingProgress> ReadingProgresses { get; set; } = new List<ReadingProgress>();

    public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
}