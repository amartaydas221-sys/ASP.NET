using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RigCraft.Data;

namespace RigCraft.Controllers
{
    public class HomeController : Controller
    {
        private readonly RigCraftDbContext _context;

        public HomeController(RigCraftDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var featured = await _context.Products.Take(4).ToListAsync();
            return View(featured);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new Models.ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}