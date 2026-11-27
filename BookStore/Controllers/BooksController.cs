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
    public class BooksController : Controller
    {
        private readonly BookStoreDbContext _context;

        public BooksController(BookStoreDbContext context)
        {
            _context = context;
        }

        // GET: /Books
        public async Task<IActionResult> Index(string? search, string? category, string? difficulty, string? sort, int page = 1)
        {
            var query = _context.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(b => b.Title.ToLower().Contains(s) || b.Author.ToLower().Contains(s) || b.Category.ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "All")
            {
                query = query.Where(b => b.Category == category);
            }

            query = sort switch
            {
                "price_asc" => query.OrderBy(b => b.Price),
                "price_desc" => query.OrderByDescending(b => b.Price),
                "rating" => query.OrderByDescending(b => b.Rating),
                _ => query.OrderByDescending(b => b.Id)
            };

            var books = await query.ToListAsync();

            // Filter in-memory for Difficulty since it's [NotMapped]
            if (!string.IsNullOrWhiteSpace(difficulty) && difficulty != "All")
            {
                books = books.Where(b => string.Equals(b.DifficultyLevel, difficulty, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var categories = await _context.Books
                .Select(b => b.Category)
                .Distinct()
                .ToListAsync();

            var viewModel = new BookCatalogViewModel
            {
                Books = books,
                Search = search,
                Category = category,
                Difficulty = difficulty,
                Sort = sort,
                Categories = categories,
                CurrentPage = page
            };

            return View(viewModel);
        }

        // GET: /Books/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.CourseBooks)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null) return NotFound();

            ViewBag.SimilarBooks = await _context.Books
                .Where(b => b.Category == book.Category && b.Id != id)
                .Take(4)
                .ToListAsync();

            return View(book);
        }

        // GET: /Books/Compare
        [HttpGet]
        public async Task<IActionResult> Compare(int? b1, int? b2, int? b3, int? book1Id, int? book2Id, int? book3Id)
        {
            // Support both ?b1=..&b2=.. and ?book1Id=..&book2Id=..
            book1Id ??= b1;
            book2Id ??= b2;
            book3Id ??= b3;

            var allBooks = await _context.Books.OrderBy(b => b.Title).ToListAsync();

            // Default to first two different books if none selected
            if (!book1Id.HasValue && !book2Id.HasValue && allBooks.Count >= 2)
            {
                book1Id = allBooks[0].Id;
                book2Id = allBooks[1].Id;
            }
            else if (!book1Id.HasValue && allBooks.Count > 0)
            {
                book1Id = allBooks[0].Id;
            }
            else if (!book2Id.HasValue && allBooks.Count > 1)
            {
                book2Id = allBooks.FirstOrDefault(b => b.Id != book1Id)?.Id ?? allBooks[1].Id;
            }

            var vm = new BookCompareViewModel
            {
                AvailableBooks = allBooks,
                Book1Id = book1Id,
                Book2Id = book2Id,
                Book3Id = book3Id,
                Book1 = book1Id.HasValue ? allBooks.FirstOrDefault(b => b.Id == book1Id.Value) : null,
                Book2 = book2Id.HasValue ? allBooks.FirstOrDefault(b => b.Id == book2Id.Value) : null,
                Book3 = book3Id.HasValue ? allBooks.FirstOrDefault(b => b.Id == book3Id.Value) : null
            };

            if (vm.Book1 != null && vm.Book2 != null)
            {
                vm.RecommendedChoice = vm.Book1.Rating >= vm.Book2.Rating ? vm.Book1.Title : vm.Book2.Title;
                vm.RecommendationReason = "Rated highest by semester students for course-syllabus alignment and conceptual clarity.";
            }

            return View(vm);
        }
    }
}