using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class StudentController : Controller
    {
        private readonly BookStoreDbContext _context;

        public StudentController(BookStoreDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction(nameof(Dashboard));
        }

        public async Task<IActionResult> Dashboard()
        {
            // 1. Get student profile with exact properties
            var student = await _context.Users.FirstOrDefaultAsync()
                ?? new User
                {
                    FullName = "Ahmed Tanvir",
                    Email = "student@aiub.edu",
                    University = "AIUB",
                    Department = "Computer Science and Engineering",
                    Semester = "3rd Semester"
                };

            // 2. In progress readings
            var inProgress = await _context.ReadingProgresses
                .Include(r => r.Book)
                .Where(r => r.Status != "Completed")
                .ToListAsync();

            // 3. Upcoming tasks (using TaskDescription & CourseName)
            var upcomingTasks = await _context.StudyPlanTasks
                .Where(t => !t.IsCompleted)
                .Take(4)
                .ToListAsync();

            // 4. Recommended syllabus books
            var recommendedBooks = await _context.Books
                .OrderByDescending(b => b.Rating)
                .Take(3)
                .ToListAsync();

            // 5. Recent orders (using CreatedAt)
            var recentOrders = await _context.Orders
                .OrderByDescending(o => o.CreatedAt)
                .Take(3)
                .ToListAsync();

            var vm = new StudentDashboardViewModel
            {
                Student = student,
                InProgressBooks = inProgress,
                UpcomingDeadlines = upcomingTasks,
                RecommendedSyllabusBooks = recommendedBooks,
                RecentOrders = recentOrders
            };

            return View(vm);
        }
    }
}