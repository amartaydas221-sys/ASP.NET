namespace BookStore.Models
{
    public class CommunityPostModel
    {
        public int Id { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorUniversity { get; set; } = "AIUB";
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Category { get; set; } = "General";
        public int LikesCount { get; set; }
        public int CommentsCount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<string> Tags { get; set; } = new List<string>();
    }

    public class CommunityHubViewModel
    {
        public List<CommunityPostModel> Posts { get; set; } = new List<CommunityPostModel>();
        public string? SelectedCategory { get; set; }
        public string? SearchTerm { get; set; }
        public List<string> TrendingTags { get; set; } = new List<string>();
    }
}