using System;

namespace BookStore.Data.Entities
{
    public class ResaleBook
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string? Edition { get; set; }
        public string Condition { get; set; } = "Good";
        public decimal OriginalPrice { get; set; }
        public decimal ResalePrice { get; set; }
        public string? Location { get; set; }
        public string? ContactPhone { get; set; }
        public string? PreferredContactMethod { get; set; }
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; } = "Available";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Clean database foreign key and navigation
        public int SellerId { get; set; }
        public virtual User? Seller { get; set; }
    }
}