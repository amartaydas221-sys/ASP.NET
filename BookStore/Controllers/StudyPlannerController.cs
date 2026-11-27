using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class StudyPlannerController : Controller
    {
        private readonly BookStoreDbContext _context;

        public StudyPlannerController(BookStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Get student's study plan
            var plan = await _context.StudyPlans.FirstOrDefaultAsync(p => p.UserId == 1);

            // 2. Load tasks directly from StudyPlanTasks DbSet (Zero navigation errors)
            var tasks = await _context.StudyPlanTasks.ToListAsync();

            int completed = tasks.Count(t => t.IsCompleted);
            int total = tasks.Count;
            double percentage = total > 0 ? (completed / (double)total) * 100 : 0;

            var vm = new StudyPlannerViewModel
            {
                ActivePlan = plan,
                WeeklyTasks = tasks,
                CompletedTasksCount = completed,
                PendingTasksCount = total - completed,
                CompletionPercentage = Math.Round(percentage, 1)
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleTask(int taskId)
        {
            var task = await _context.StudyPlanTasks.FindAsync(taskId);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}