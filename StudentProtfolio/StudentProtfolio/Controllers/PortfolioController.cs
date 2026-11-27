using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentProtfolio.Data;
using StudentProtfolio.Models;

namespace StudentProtfolio.Controllers
{
    public class PortfolioController : BaseController
    {
        public PortfolioController(StudentPortfolioDbContext context) : base(context)
        {
        }

        private int GetActiveId(int? id) => id ?? (ViewBag.ActiveStudentId ?? 1);

        // =========================================================================
        // 1. DASHBOARD
        // =========================================================================
        public IActionResult Dashboard(int? id)
        {
            int studentId = GetActiveId(id);
            var student = _context.Students
                .Include(s => s.Skills)
                .Include(s => s.Projects)
                .Include(s => s.Messages)
                .FirstOrDefault(s => s.StudentId == studentId);

            if (student == null) return NotFound();

            return View(student);
        }

        // =========================================================================
        // 2. CONTENT (Manage Projects)
        // =========================================================================
        [HttpGet]
        public IActionResult Content(int? id)
        {
            int studentId = GetActiveId(id);
            var projects = _context.Projects
                .Where(p => p.StudentId == studentId)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            ViewBag.StudentId = studentId;

            // Automatically uses Views/Portfolio/Content.cshtml
            return View(projects);
        }

        [HttpPost]
        public IActionResult AddContent(Project project, int? id)
        {
            int studentId = GetActiveId(id);
            project.StudentId = studentId;
            project.CreatedAt = DateTime.Now;

            // Handle optional URL and auto-prefix https:// if missing
            if (string.IsNullOrWhiteSpace(project.ProjectUrl))
            {
                project.ProjectUrl = null;
                ModelState.Remove("ProjectUrl");
            }
            else if (!project.ProjectUrl.StartsWith("http://") && !project.ProjectUrl.StartsWith("https://"))
            {
                project.ProjectUrl = "https://" + project.ProjectUrl;
            }

            if (ModelState.IsValid)
            {
                _context.Projects.Add(project);
                _context.SaveChanges();

                TempData["Success"] = "New project added successfully!";
                return RedirectToAction(nameof(Content), new { id = studentId });
            }

            // If validation fails, reload list and display errors
            var projects = _context.Projects
                .Where(p => p.StudentId == studentId)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            ViewBag.StudentId = studentId;

            // Automatically uses Views/Portfolio/Content.cshtml
            return View(projects);
        }

        public IActionResult DeleteContent(int id, int studentId)
        {
            var project = _context.Projects.Find(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                _context.SaveChanges();
                TempData["Success"] = "Project deleted successfully.";
            }
            return RedirectToAction(nameof(Content), new { id = studentId });
        }

        // =========================================================================
        // 3. SKILL (List)
        // =========================================================================
        [HttpGet]
        public IActionResult Skill(int? id)
        {
            int studentId = GetActiveId(id);
            var skills = _context.Skills
                .Where(s => s.StudentId == studentId)
                .OrderBy(s => s.Category)
                .ToList();

            ViewBag.StudentId = studentId;
            return View(skills);
        }

        // =========================================================================
        // 4. CREATE SKILL
        // =========================================================================
        [HttpGet]
        public IActionResult CreateSkill(int? id)
        {
            int studentId = GetActiveId(id);
            var model = new Skill { StudentId = studentId };
            return View(model);
        }

        [HttpPost]
        public IActionResult CreateSkill(Skill skill, int? id)
        {
            int studentId = GetActiveId(id);
            skill.StudentId = studentId;

            if (!ModelState.IsValid)
            {
                return View(skill);
            }

            _context.Skills.Add(skill);
            _context.SaveChanges();

            TempData["Success"] = "New skill added successfully!";
            return RedirectToAction(nameof(Skill), new { id = studentId });
        }

        public IActionResult DeleteSkill(int id, int studentId)
        {
            var skill = _context.Skills.Find(id);
            if (skill != null)
            {
                _context.Skills.Remove(skill);
                _context.SaveChanges();
                TempData["Success"] = "Skill deleted successfully.";
            }
            return RedirectToAction(nameof(Skill), new { id = studentId });
        }

        // =========================================================================
        // 5. MESSAGE (Inbox)
        // =========================================================================
        [HttpGet]
        public IActionResult Message(int? id)
        {
            int studentId = GetActiveId(id);
            var messages = _context.Messages
                .Where(m => m.StudentId == studentId)
                .OrderByDescending(m => m.SentAt)
                .ToList();

            ViewBag.StudentId = studentId;
            return View(messages);
        }

        public IActionResult DeleteMessage(int id, int studentId)
        {
            var msg = _context.Messages.Find(id);
            if (msg != null)
            {
                _context.Messages.Remove(msg);
                _context.SaveChanges();
                TempData["Success"] = "Message deleted.";
            }
            return RedirectToAction(nameof(Message), new { id = studentId });
        }

        // =========================================================================
        // 6. USER SETTINGS (Edit Profile)
        // =========================================================================
        [HttpGet]
        public IActionResult Settings(int? id)
        {
            int studentId = GetActiveId(id);
            var student = _context.Students.Find(studentId);
            if (student == null) return NotFound();

            return View(student);
        }

        [HttpPost]
        public IActionResult Settings(Student model, int? id)
        {
            int studentId = GetActiveId(id);

            // Fetch existing entity from database to avoid EF tracking conflicts
            var existingStudent = _context.Students.Find(studentId);
            if (existingStudent == null)
            {
                return NotFound();
            }

            // Update properties
            existingStudent.FullName = model.FullName;
            existingStudent.Email = model.Email;
            existingStudent.Title = model.Title;
            existingStudent.AboutMe = model.AboutMe;
            existingStudent.Phone = model.Phone;
            existingStudent.Address = model.Address;
            existingStudent.GithubUrl = model.GithubUrl;
            existingStudent.LinkedinUrl = model.LinkedinUrl;

            // Commit changes to SQL Server
            _context.SaveChanges();

            TempData["Success"] = "User settings updated successfully!";
            return RedirectToAction(nameof(Settings), new { id = studentId });
        }

        // =========================================================================
        // 7. DOWNLOAD (Print-ready Single-Page Resume)
        // =========================================================================
        public IActionResult Download(int? id)
        {
            int studentId = GetActiveId(id);
            var student = _context.Students
                .Include(s => s.Skills)
                .Include(s => s.Projects)
                .FirstOrDefault(s => s.StudentId == studentId);

            if (student == null) return NotFound();

            return View(student);
        }
    }
}