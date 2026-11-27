using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;

namespace BookStore.Controllers
{
    public class ResaleController : Controller
    {
        private readonly BookStoreDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ResaleController(BookStoreDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // ==========================================
        // 1. SECOND-HAND MARKETPLACE (/Resale)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index(string? search, string? condition, decimal? maxPrice)
        {
            var query = _context.ResaleBooks.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b => b.Title.Contains(search) || b.Author.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(condition))
            {
                query = query.Where(b => b.Condition == condition);
            }

            if (maxPrice.HasValue && maxPrice > 0)
            {
                query = query.Where(b => b.ResalePrice <= maxPrice.Value);
            }

            var books = await query.OrderByDescending(b => b.Id).ToListAsync();

            var model = new ResaleListViewModel
            {
                ResaleBooks = books,
                SearchTerm = search,
                SelectedCondition = condition,
                MaxPrice = maxPrice
            };

            return View(model);
        }

        // ==========================================
        // 2. CREATE LISTING (GET /Resale/Create)
        // ==========================================
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateResaleViewModel());
        }

        // ==========================================
        // 3. PUBLISH LISTING (POST /Resale/Create)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateResaleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. Handle Book Photo Upload
            string finalImageUrl = "/images/default-book.png";

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", "resale");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var extension = Path.GetExtension(model.ImageFile.FileName);
                var uniqueFileName = $"book_{Guid.NewGuid():N}{extension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                finalImageUrl = $"/uploads/resale/{uniqueFileName}";
            }
            else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                finalImageUrl = model.ImageUrl;
            }

            // 2. Resolve Seller ID (Current student or first available user)
            var seller = await _context.Users.FirstOrDefaultAsync();
            int sellerId = seller?.Id ?? 1;

            // 3. Build ResaleBook entity (guaranteeing Edition is NOT NULL)
            var resale = new ResaleBook
            {
                SellerId = sellerId,
                Title = model.Title,
                Author = model.Author,
                Edition = !string.IsNullOrWhiteSpace(model.Edition) ? model.Edition : "1st Edition", // Solves Msg 515 NULL error
                OriginalPrice = model.OriginalPrice ?? (model.ResalePrice * 1.4m),
                ResalePrice = model.ResalePrice,
                Condition = !string.IsNullOrWhiteSpace(model.Condition) ? model.Condition : "Good",
                Location = !string.IsNullOrWhiteSpace(model.CampusLocation) ? model.CampusLocation : "Main Campus",
                ContactPhone = model.ContactPhone ?? "01700000000",
                PreferredContactMethod = model.PreferredContactMethod ?? "Phone",
                ImageUrl = finalImageUrl,
                Description = model.Description ?? "Second-hand textbook in readable condition.",
                Status = "Available",
                CreatedAt = DateTime.UtcNow
            };

            _context.ResaleBooks.Add(resale);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"\"{resale.Title}\" has been published to the Second-Hand marketplace!";
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 4. LISTING DETAILS (/Resale/Details/{id})
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.ResaleBooks.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
            {
                TempData["ErrorMessage"] = "Listing not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(book);
        }

        // ==========================================
        // 5. MY LISTINGS (/Resale/MyListings)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> MyListings()
        {
            var listings = await _context.ResaleBooks
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(listings);
        }
    }
}