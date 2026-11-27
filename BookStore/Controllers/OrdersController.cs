using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class OrdersController : Controller
    {
        private readonly BookStoreDbContext _context;

        public OrdersController(BookStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Fixed: Uses OrderItems
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(new OrderHistoryViewModel { Orders = orders });
        }
    }
}