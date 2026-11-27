using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using RigCraft.Data;
using RigCraft.Models;

namespace RigCraft.Controllers
{
    public class PcBuilderController : Controller
    {
        private const string CartSessionKey = "RigCraft_Cart";
        private readonly RigCraftDbContext _context;

        public PcBuilderController(RigCraftDbContext context)
        {
            _context = context;
        }

        // GET: /PcBuilder
        public async Task<IActionResult> Index(int? cpuId, int? moboId, int? ramId, int? gpuId, int? psuId, int? caseId)
        {
            var model = new PcBuilderViewModel();

            if (cpuId.HasValue) model.Cpu = await _context.Products.FindAsync(cpuId.Value);
            if (moboId.HasValue) model.Motherboard = await _context.Products.FindAsync(moboId.Value);
            if (ramId.HasValue) model.Ram = await _context.Products.FindAsync(ramId.Value);
            if (gpuId.HasValue) model.Gpu = await _context.Products.FindAsync(gpuId.Value);
            if (psuId.HasValue) model.Psu = await _context.Products.FindAsync(psuId.Value);
            if (caseId.HasValue) model.Case = await _context.Products.FindAsync(caseId.Value);

            // ==========================================
            // HARDWARE COMPATIBILITY ENGINE
            // ==========================================
            int estimatedDraw = 60; // Baseline draw for motherboard chipset, fans, SSD

            // 1. Socket Verification (CPU vs Motherboard)
            if (model.Cpu != null && model.Motherboard != null)
            {
                if (!string.Equals(model.Cpu.SocketType, model.Motherboard.SocketType, StringComparison.OrdinalIgnoreCase))
                {
                    model.CompatibilityWarnings.Add(
                        $"Socket Mismatch: CPU '{model.Cpu.Name}' ({model.Cpu.SocketType}) does not fit Motherboard '{model.Motherboard.Name}' ({model.Motherboard.SocketType}).");
                }
            }

            // 2. RAM Memory Standard (RAM vs Motherboard)
            if (model.Ram != null && model.Motherboard != null)
            {
                if (!string.Equals(model.Ram.RamType, model.Motherboard.RamType, StringComparison.OrdinalIgnoreCase))
                {
                    model.CompatibilityWarnings.Add(
                        $"RAM Generation Conflict: Memory '{model.Ram.Name}' is {model.Ram.RamType}, but Motherboard supports {model.Motherboard.RamType}.");
                }
            }

            // 3. Form Factor Fit (Motherboard vs Case)
            if (model.Motherboard != null && model.Case != null)
            {
                if (model.Case.FormFactor == "Micro-ATX" && model.Motherboard.FormFactor == "ATX")
                {
                    model.CompatibilityWarnings.Add(
                        $"Form Factor Conflict: ATX Motherboard '{model.Motherboard.Name}' will not physically fit in Micro-ATX Case '{model.Case.Name}'.");
                }
            }

            // 4. Power Supply Budget & Overhead Check
            if (model.Cpu?.WattageDraw != null) estimatedDraw += model.Cpu.WattageDraw.Value;
            if (model.Gpu?.WattageDraw != null) estimatedDraw += model.Gpu.WattageDraw.Value;
            model.EstimatedWattage = estimatedDraw;

            if (model.Psu != null)
            {
                int recommendedWattage = (int)(estimatedDraw * 1.25);
                if ((model.Psu.PsuWattage ?? 0) < recommendedWattage)
                {
                    model.CompatibilityWarnings.Add(
                        $"PSU Warning: Estimated system load is {estimatedDraw}W. A minimum {recommendedWattage}W PSU is recommended for safe operation.");
                }
            }

            // 5. Total Build Price Calculation
            model.TotalPrice = (model.Cpu?.Price ?? 0)
                             + (model.Motherboard?.Price ?? 0)
                             + (model.Ram?.Price ?? 0)
                             + (model.Gpu?.Price ?? 0)
                             + (model.Psu?.Price ?? 0)
                             + (model.Case?.Price ?? 0);

            return View(model);
        }

        // GET: /PcBuilder/ChoosePart?categorySlug=cpu
        public async Task<IActionResult> ChoosePart(string categorySlug, int? currentCpuId, int? currentMoboId, int? currentRamId, int? currentGpuId, int? currentPsuId, int? currentCaseId)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Slug == categorySlug);
            if (category == null) return NotFound();

            var products = await _context.Products
                .Where(p => p.CategoryId == category.CategoryId && p.StockQuantity > 0)
                .ToListAsync();

            ViewBag.CategorySlug = categorySlug;
            ViewBag.CategoryName = category.Name;

            // Carry existing part selections forward across slot choices
            ViewBag.CpuId = currentCpuId;
            ViewBag.MoboId = currentMoboId;
            ViewBag.RamId = currentRamId;
            ViewBag.GpuId = currentGpuId;
            ViewBag.PsuId = currentPsuId;
            ViewBag.CaseId = currentCaseId;

            return View(products);
        }

        // POST: /PcBuilder/AddBuildToCart
        [HttpPost]
        public async Task<IActionResult> AddBuildToCart(int? cpuId, int? moboId, int? ramId, int? gpuId, int? psuId, int? caseId)
        {
            var selectedIds = new[] { cpuId, moboId, ramId, gpuId, psuId, caseId }
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .ToList();

            if (!selectedIds.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            var products = await _context.Products
                .Where(p => selectedIds.Contains(p.ProductId))
                .ToListAsync();

            var cart = GetCartFromSession();

            foreach (var product in products)
            {
                var existingItem = cart.FirstOrDefault(i => i.ProductId == product.ProductId);
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        ProductId = product.ProductId,
                        ProductName = product.Name,
                        Brand = product.Brand,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }
            }

            SaveCartToSession(cart);
            return RedirectToAction("Index", "Cart");
        }

        // ==========================================
        // SESSION STORAGE HELPERS
        // ==========================================
        private List<CartItem> GetCartFromSession()
        {
            var json = HttpContext.Session.GetString(CartSessionKey);
            return json == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(json)!;
        }

        private void SaveCartToSession(List<CartItem> cart)
        {
            HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
        }
    }
}