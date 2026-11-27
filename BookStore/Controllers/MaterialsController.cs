using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;

namespace BookStore.Controllers
{
    public class MaterialsController : Controller
    {
        private readonly BookStoreDbContext _context;

        public MaterialsController(BookStoreDbContext context)
        {
            _context = context;
        }

        // GET: /Materials
        public async Task<IActionResult> Index(
            string? subject,
            string? type,
            string? search)
        {
            var query = _context.StudyMaterials
                .Where(m => m.Status == "Approved")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var value = search.Trim().ToLower();

                query = query.Where(m =>
                    m.Title.ToLower().Contains(value) ||
                    m.Subject.ToLower().Contains(value));
            }

            if (!string.IsNullOrWhiteSpace(subject))
            {
                query = query.Where(m => m.Subject == subject);
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                query = query.Where(m => m.Category == type);
            }

            var viewModel = new MaterialHubViewModel
            {
                Materials = await query
                    .OrderByDescending(m => m.DownloadsCount)
                    .ToListAsync(),
                SelectedSubject = subject,
                SelectedMaterialType = type,
                SearchTerm = search
            };

            ViewBag.Categories = new[]
            {
                "All",
                "Lecture Notes",
                "Lab Reports and Practice Sheets",
                "Programming Tutorials",
                "Exam Preparation Materials",
                "Assignment Resources",
                "Research Papers and Guides"
            };

            return View(viewModel);
        }

        // POST: /Materials/Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(string title, string subject, string category, decimal price, bool isFree, string description)
        {
            var material = new StudyMaterial
            {
                UploaderId = 1,
                Title = title,
                Subject = subject,
                Category = category,
                Price = isFree ? 0 : price,
                IsFree = isFree,
                FileUrl = "/downloads/sample-notes.pdf",
                Description = description,
                Status = "Approved",
                CreatedAt = DateTime.UtcNow,
                Rating = 5.0,
                DownloadsCount = 1
            };

            _context.StudyMaterials.Add(material);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Study material published successfully to the marketplace!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Materials/Download/5
        public async Task<IActionResult> Download(int id)
        {
            var material = await _context.StudyMaterials.FindAsync(id);
            if (material == null) return NotFound();

            material.DownloadsCount += 1;
            await _context.SaveChangesAsync();

            var content = $@"=====================================================
EDUSHELF ACADEMIC RESOURCE HUB
Title: {material.Title}
Subject: {material.Subject}
Category: {material.Category}
Rating: {material.Rating:F1} | Downloads: {material.DownloadsCount}
=====================================================

DESCRIPTION & SYLLABUS ALIGNMENT:
{material.Description}

STUDY RECOMMENDATION:
- Review key theorems and code snippets.
- Use EduShelf Textbook Catalog for complementary reading.
- Test your retention using EduShelf Assessment Quizzes.

(c) 2026 EduShelf - Intelligent Academic Marketplace";

            var bytes = Encoding.UTF8.GetBytes(content);
            var fileName = $"{material.Title.Replace(" ", "_")}_Summary.txt";
            return File(bytes, "text/plain", fileName);
        }
    }       
}