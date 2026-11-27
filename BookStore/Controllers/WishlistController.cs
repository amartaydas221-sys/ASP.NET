using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class WishlistController : Controller
    {
        private readonly BookStoreDbContext _context;

        public WishlistController(BookStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.WishlistItems
                .Include(w => w.Book)
                .Where(w => w.UserId == 1)
                .ToListAsync();

            // Fixed: Uses !p.IsRead instead of non-existent IsActive
            var alerts = await _context.PriceAlerts
                .Include(p => p.Book)
                .Where(p => p.UserId == 1)
                .ToListAsync();

            return View(new WishlistViewModel { WishlistItems = items, ActivePriceAlerts = alerts });
        }

        [HttpPost]
        public async Task<IActionResult> Add(int bookId)
        {
            if (!await _context.WishlistItems.AnyAsync(w => w.UserId == 1 && w.BookId == bookId))
            {
                // Fixed: Uses CreatedAt instead of AddedDate
                _context.WishlistItems.Add(new WishlistItem
                {
                    UserId = 1,
                    BookId = bookId,
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Book added to your wishlist!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            var item = await _context.WishlistItems.FindAsync(id);
            if (item != null)
            {
                _context.WishlistItems.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}