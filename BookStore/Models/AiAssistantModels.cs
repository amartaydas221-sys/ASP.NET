using System;
using System.Collections.Generic;
using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class AiMessageDto
    {
        public string Content { get; set; } = string.Empty;
        public bool IsUser { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class AiAssistantViewModel
    {
        public string? Prompt { get; set; }
        public string? Response { get; set; }
        public List<AiMessageDto> Messages { get; set; } = new List<AiMessageDto>();
        public List<Book> RecommendedBooks { get; set; } = new List<Book>();
    }
}