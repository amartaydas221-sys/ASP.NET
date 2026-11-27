using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStore.Data;
using BookStore.Models;

namespace BookStore.Controllers
{
    // Require Admin authentication to access ANY action in this controller
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly BookStoreDbContext _context;

        public AdminController(BookStoreDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. ADMIN DASHBOARD (/Admin or /Admin/Dashboard)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return await Dashboard();
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var totalBooks = await _context.Books.CountAsync();
            var totalOrders = await _context.Orders.CountAsync();
            var totalResales = await _context.ResaleBooks.CountAsync();
            var totalStudents = await _context.Users.CountAsync();

            var totalRevenue = await _context.Orders
                .Where(o => o.Status != "Cancelled")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Book)
                .OrderByDescending(o => o.Id)
                .Take(8)
                .ToListAsync();

            var recentBooks = await _context.Books
                .OrderByDescending(b => b.Id)
                .Take(5)
                .ToListAsync();

            var model = new AdminDashboardModel
            {
                TotalBooks = totalBooks,
                TotalOrders = totalOrders,
                TotalResaleListings = totalResales,
                TotalStudents = totalStudents,
                TotalRevenue = totalRevenue,
                RecentOrders = recentOrders,
                RecentBooks = recentBooks
            };

            return View(model);
        }

        // ==========================================
        // 2. UPDATE ORDER STATUS (Processing, Shipped, Delivered)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Order #{order.OrderNumber} status updated to '{status}'.";
            }

            return RedirectToAction(nameof(Dashboard));
        }
    }
}