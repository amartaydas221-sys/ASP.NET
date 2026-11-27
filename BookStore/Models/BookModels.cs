using System.Collections.Generic;
using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class BookCatalogViewModel
    {
        public List<Book> Books { get; set; } = new List<Book>();

        public string? Search { get; set; }
        public string? SearchTerm { get => Search; set => Search = value; }

        public string? Category { get; set; }
        public string? SelectedCategory { get => Category; set => Category = value; }

        public string? Difficulty { get; set; }
        public string? Sort { get; set; }
        public List<string> Categories { get; set; } = new List<string>();

        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int TotalItems { get; set; } = 0;
    }
}