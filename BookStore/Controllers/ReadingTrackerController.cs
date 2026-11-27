using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class ReadingTrackerController : Controller
    {
        private readonly BookStoreDbContext _context;

        public ReadingTrackerController(BookStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var readings = await _context.ReadingProgresses
                .Include(r => r.Book)
                .Where(r => r.UserId == 1)
                .ToListAsync();

            var vm = new ReadingTrackerViewModel
            {
                ActiveReadings = readings.Where(r => r.Status != "Completed").ToList(),
                CompletedReadings = readings.Where(r => r.Status == "Completed").ToList(),
                TotalHoursReadThisMonth = readings.Sum(r => r.TotalHoursRead),
                CurrentReadingStreakDays = 7
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProgress(int id, int currentChapter)
        {
            var item = await _context.ReadingProgresses.FindAsync(id);
            if (item != null)
            {
                item.CurrentChapter = Math.Min(item.TotalChapters, Math.Max(0, currentChapter));
                item.ProgressPercentage = item.TotalChapters > 0
                    ? (item.CurrentChapter * 100) / item.TotalChapters
                    : 0;

                if (item.CurrentChapter >= item.TotalChapters)
                {
                    item.Status = "Completed";
                }

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}