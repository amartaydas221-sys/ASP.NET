using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RigCraft.Data;
using RigCraft.Models;

namespace RigCraft.Controllers
{
    // THIS FIXES BOTH URLS: /Product AND /Products will now both work!
    [Route("Product")]
    [Route("Products")]
    public class ProductController : Controller
    {
        private readonly RigCraftDbContext _context;

        public ProductController(RigCraftDbContext context)
        {
            _context = context;
        }

        // GET: /Product OR /Products
        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index(string? category, string? search, decimal? minPrice, decimal? maxPrice, string? sort)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category.Slug == category);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name.Contains(search) || p.Brand.Contains(search));

            if (minPrice.HasValue) query = query.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue) query = query.Where(p => p.Price <= maxPrice.Value);

            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                _ => query.OrderBy(p => p.Name)
            };

            var viewModel = new ProductCatalogViewModel
            {
                Products = await query.ToListAsync(),
                Categories = await _context.Categories.ToListAsync(),
                SelectedCategory = category,
                SearchTerm = search,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SortOrder = sort
            };

            return View(viewModel);
        }

        // GET: /Product/Details/5 OR /Products/Details/5
        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            return View(product);
        }
    }
}