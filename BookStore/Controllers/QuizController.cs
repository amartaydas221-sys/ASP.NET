using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;

namespace BookStore.Controllers
{
    public class QuizController : Controller
    {
        private readonly BookStoreDbContext _context;

        public QuizController(BookStoreDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. LIST ALL QUIZZES (/Quiz)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index(string? subject, string? search)
        {
            var query = _context.Quizzes
                .Include(q => q.QuizQuestions)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(subject))
            {
                query = query.Where(q => q.Subject == subject);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(q => q.Title.Contains(search) || (q.Subject != null && q.Subject.Contains(search)));
            }

            var quizzes = await query.ToListAsync();
            var subjects = await _context.Quizzes
                .Where(q => !string.IsNullOrEmpty(q.Subject))
                .Select(q => q.Subject!)
                .Distinct()
                .ToListAsync();

            List<QuizResult> pastResults = new List<QuizResult>();
            try
            {
                pastResults = await _context.QuizResults.Take(5).ToListAsync();
            }
            catch
            {
                pastResults = new List<QuizResult>();
            }

            var model = new QuizListViewModel
            {
                AvailableQuizzes = quizzes,
                PastResults = pastResults,
                Subjects = subjects,
                SelectedSubject = subject,
                SearchTerm = search
            };

            return View(model);
        }

        // ==========================================
        // 2. TAKE QUIZ (/Quiz/Take/{id})
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Take(int id)
        {
            var quiz = await _context.Quizzes
                .Include(q => q.QuizQuestions)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (quiz == null)
            {
                TempData["ErrorMessage"] = "Selected quiz not found.";
                return RedirectToAction("Index");
            }

            return View(quiz);
        }

        // ==========================================
        // 3. SUBMIT & EVALUATE ANSWERS (POST /Quiz/Submit)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int quizId, Dictionary<int, string>? answers)
        {
            var questions = await _context.QuizQuestions
                .Where(q => q.QuizId == quizId)
                .ToListAsync();

            int total = questions.Count;
            int score = 0;

            if (answers != null && answers.Any())
            {
                foreach (var q in questions)
                {
                    if (answers.TryGetValue(q.Id, out var selectedOption))
                    {
                        // Check against CorrectOption in database
                        if (string.Equals(selectedOption?.Trim(), q.CorrectOption?.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            score++;
                        }
                    }
                }
            }

            int percentage = total > 0 ? (int)((double)score / total * 100) : 0;

            // Save results to TempData for the Result view
            TempData["QuizScore"] = score;
            TempData["TotalQuestions"] = total;
            TempData["Percentage"] = percentage;

            return RedirectToAction("Result", new { id = quizId });
        }

        // ==========================================
        // 4. DISPLAY RESULT SUMMARY (/Quiz/Result/{id})
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Result(int id)
        {
            var quiz = await _context.Quizzes.FirstOrDefaultAsync(q => q.Id == id);
            if (quiz == null)
            {
                return RedirectToAction("Index");
            }

            int score = TempData["QuizScore"] as int? ?? 0;
            int total = TempData["TotalQuestions"] as int? ?? 4;
            int percentage = TempData["Percentage"] as int? ?? (total > 0 ? (int)((double)score / total * 100) : 0);

            // Pass the model into View() to prevent NullReferenceException in Result.cshtml
            var model = new QuizResultViewModel
            {
                Quiz = quiz,
                CorrectAnswers = score,
                TotalQuestions = total,
                Percentage = percentage
            };

            return View(model);
        }
    }
}