using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookStore.Data;
using BookStore.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookStoreDbContext _context;

        public HomeController(BookStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Retrieve top rated textbooks safely
            ViewBag.FeaturedBooks = await _context.Books
                .OrderByDescending(b => b.Rating)
                .Take(4)
                .ToListAsync() ?? new List<Book>();

            // 2. Retrieve available resale books safely
            ViewBag.UsedBooks = await _context.ResaleBooks
                .Include(r => r.Seller)
                .Where(r => r.Status == "Available")
                .Take(4)
                .ToListAsync() ?? new List<ResaleBook>();

            return View();
        }

        public IActionResult Error() => View();
    }
}