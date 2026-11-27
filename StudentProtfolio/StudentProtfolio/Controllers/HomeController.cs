using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentProtfolio.Data;
using StudentProtfolio.Models; // <-- MAKE SURE THIS IS HERE

namespace StudentProtfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly StudentPortfolioDbContext _context;

        public HomeController(StudentPortfolioDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int id = 1)
        {
            var student = _context.Students
                .Include(s => s.Skills)
                .Include(s => s.Projects)
                .FirstOrDefault(s => s.StudentId == id);

            if (student == null) return NotFound();

            return View(student);
        }

        [HttpPost]
        public IActionResult SendMessage(Message message)
        {
            if (ModelState.IsValid)
            {
                _context.Messages.Add(message);
                _context.SaveChanges();
                TempData["Success"] = "Your message was sent successfully!";
            }
            return RedirectToAction(nameof(Index), new { id = message.StudentId });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}