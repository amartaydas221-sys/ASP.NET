using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class RoadmapController : Controller
    {
        private readonly BookStoreDbContext _context;

        public RoadmapController(BookStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? role)
        {
            var selectedRole = role ?? "Full Stack .NET Developer";
            var allBooks = await _context.Books.Take(6).ToListAsync();

            var stages = new List<RoadmapStageModel>
            {
                new RoadmapStageModel
                {
                    StageNumber = 1,
                    Title = "Foundations: C# Language & Object-Oriented Design",
                    Description = "Master OOP, Memory Management, Interfaces, and Modern C# 12 features.",
                    KeySkills = new List<string> { "C# 12", "OOP", "LINQ", "Memory Diagnostics" },
                    EssentialBooks = allBooks.Where(b => b.Subject.Contains("Development") || b.Subject.Contains("Algorithms")).Take(2).ToList()
                },
                new RoadmapStageModel
                {
                    StageNumber = 2,
                    Title = "Backend Architecture: ASP.NET Core & EF Core",
                    Description = "Build scalable REST APIs, dependency injection, middleware pipelines, and SQL databases.",
                    KeySkills = new List<string> { "ASP.NET Core", "EF Core", "RESTful APIs", "SQL Server" },
                    EssentialBooks = allBooks.Skip(2).Take(2).ToList()
                },
                new RoadmapStageModel
                {
                    StageNumber = 3,
                    Title = "Cloud & Microservices: Docker, Azure, Security",
                    Description = "Deploy cloud-native services with Docker, Kubernetes, CI/CD, and JWT authentication.",
                    KeySkills = new List<string> { "Docker", "Azure App Services", "Microservices", "OAuth2" },
                    EssentialBooks = allBooks.Skip(4).Take(2).ToList()
                }
            };

            return View(new SkillRoadmapViewModel { SelectedCareerRole = selectedRole, Stages = stages });
        }
    }
}