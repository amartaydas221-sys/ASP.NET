using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RigCraft.Data;
using RigCraft.Models;

namespace RigCraft.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly RigCraftDbContext _context;

        public ChatController(RigCraftDbContext context)
        {
            _context = context;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return Ok(new ChatResponse { Reply = "Hello! I am RigBot. How can I assist you with your PC build today?" });
            }

            var text = request.Message.Trim().ToLower();
            var response = new ChatResponse();

            // 1. Payment Questions
            if (text.Contains("bkash") || text.Contains("nagad") || text.Contains("payment") || text.Contains("pay"))
            {
                response.Reply = "We support multiple secure payment methods: 💳 Credit/Debit Cards, 🌸 bKash (Merchant: 01700-112233), and 🟠 Nagad (Merchant: 01800-445566). You can choose any of these during checkout!";
                return Ok(response);
            }

            // 2. Compatibility Questions
            if (text.Contains("compatibility") || text.Contains("compatible") || text.Contains("match"))
            {
                response.Reply = "Our Custom PC Builder automatically checks hardware compatibility! It verifies: 1) CPU & Motherboard socket match (e.g. AM5 or LGA1700), 2) RAM DDR generation (DDR4 vs DDR5), 3) Form factor (ATX vs Micro-ATX), and 4) Power supply wattage headroom.";
                return Ok(response);
            }

            // 3. Greeting
            if (text == "hi" || text == "hello" || text == "hey")
            {
                response.Reply = "Hi there! 👋 I am your RigCraft AI assistant. Ask me to recommend a CPU, GPU, find parts under a budget, or check compatibility!";
                return Ok(response);
            }

            // 4. Component Searches in Database
            if (text.Contains("gpu") || text.Contains("graphics") || text.Contains("rtx") || text.Contains("radeon"))
            {
                var gpus = await _context.Products
                    .Where(p => p.CategoryId == 4 && p.StockQuantity > 0)
                    .OrderBy(p => p.Price)
                    .Take(3)
                    .ToListAsync();

                response.Reply = "Here are our top recommended Graphics Cards in stock:";
                response.Suggestions = gpus.Select(g => new ProductSuggestion
                {
                    ProductId = g.ProductId,
                    Name = g.Name,
                    Price = g.Price,
                    Category = "GPU"
                }).ToList();

                return Ok(response);
            }

            if (text.Contains("cpu") || text.Contains("processor") || text.Contains("ryzen") || text.Contains("intel"))
            {
                var cpus = await _context.Products
                    .Where(p => p.CategoryId == 1 && p.StockQuantity > 0)
                    .OrderBy(p => p.Price)
                    .Take(3)
                    .ToListAsync();

                response.Reply = "Here are top gaming CPUs available right now:";
                response.Suggestions = cpus.Select(c => new ProductSuggestion
                {
                    ProductId = c.ProductId,
                    Name = c.Name,
                    Price = c.Price,
                    Category = "CPU"
                }).ToList();

                return Ok(response);
            }

            // 5. Default General Search Query
            var matchingProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Name.Contains(text) || p.Brand.Contains(text) || p.Category.Name.Contains(text))
                .Take(3)
                .ToListAsync();

            if (matchingProducts.Any())
            {
                response.Reply = $"I found {matchingProducts.Count} product(s) matching '{request.Message}':";
                response.Suggestions = matchingProducts.Select(p => new ProductSuggestion
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Price = p.Price,
                    Category = p.Category?.Name
                }).ToList();
            }
            else
            {
                response.Reply = "I'm not sure about that specific item, but you can explore our Parts Catalog or use the PC Builder to configure your build. Feel free to ask about CPUs, GPUs, bKash payment, or PC compatibility!";
            }

            return Ok(response);
        }
    }
}