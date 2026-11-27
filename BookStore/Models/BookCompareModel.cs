using System.Collections.Generic;
using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class BookCompareViewModel
    {
        public int? Book1Id { get; set; }
        public int? Book2Id { get; set; }
        public int? Book3Id { get; set; }

        public Book? Book1 { get; set; }
        public Book? Book2 { get; set; }
        public Book? Book3 { get; set; }

        public List<Book> AvailableBooks { get; set; } = new List<Book>();

        public string? RecommendedChoice { get; set; }
        public string? RecommendationReason { get; set; }
    }
}