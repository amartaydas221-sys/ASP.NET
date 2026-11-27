using BookStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class CommunityController : Controller
    {
        private static readonly List<CommunityPostModel> _posts = new()
        {
            new CommunityPostModel
            {
                Id = 1,
                AuthorName = "Tanvir Ahmed",
                AuthorUniversity = "AIUB",
                Title = "Best reference book for Algorithms (CLRS vs Kleinberg)?",
                Content = "Our faculty recommended Cormen's CLRS, but some seniors suggested Kleinberg's Algorithm Design. Which one is easier to grasp for midterm graph theory?",
                Category = "Book Advice",
                LikesCount = 24,
                CommentsCount = 8,
                CreatedAt = DateTime.UtcNow.AddHours(-5),
                Tags = new List<string> { "#AIUB_CSE", "#Algorithms", "#CLRS" }
            },
            new CommunityPostModel
            {
                Id = 2,
                AuthorName = "Sadia Rahman",
                AuthorUniversity = "BUET",
                Title = "Sharing solved question bank for Database Systems (CSE 311)",
                Content = "I uploaded comprehensive handwritten notes and the last 5 years' midterm question solutions to the Study Materials hub. Check it out!",
                Category = "Study Materials",
                LikesCount = 42,
                CommentsCount = 15,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                Tags = new List<string> { "#Database", "#QuestionBank", "#MidtermPrep" }
            },
            new CommunityPostModel
            {
                Id = 3,
                AuthorName = "Mahmudul Hasan",
                AuthorUniversity = "DU",
                Title = "Roadmap to become a Junior .NET Developer in Bangladesh tech market",
                Content = "Here are the top skills local tech companies in Dhaka expect: C# 12, ASP.NET Core Web API, EF Core, SQL Server, and Git.",
                Category = "Career Guidance",
                LikesCount = 56,
                CommentsCount = 22,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                Tags = new List<string> { "#DotNet8", "#CareerRoadmap", "#DhakaTech" }
            }
        };

        public IActionResult Index(string? search, string? category)
        {
            var query = _posts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Title.Contains(search, StringComparison.OrdinalIgnoreCase) || p.Content.Contains(search, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(category) && category != "All")
                query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

            var vm = new CommunityHubViewModel
            {
                Posts = query.OrderByDescending(p => p.CreatedAt).ToList(),
                SearchTerm = search,
                SelectedCategory = category,
                TrendingTags = new List<string> { "#AIUB_CSE", "#DataStructures", "#DotNet8", "#MidtermPrep" }
            };

            return View(vm);
        }
    }
}