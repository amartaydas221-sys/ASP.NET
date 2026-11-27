using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;

namespace BookStore.Controllers
{
    public class CartController : Controller
    {
        private readonly BookStoreDbContext _context;
        public const string CartSessionKey = "EduShelf_Cart";

        public CartController(BookStoreDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. VIEW SHOPPING CART (/Cart)
        // ==========================================
        [HttpGet]
        public IActionResult Index()
        {
            var cart = GetCartFromSession();

            // Checks both folder locations so it never fails
            if (System.IO.File.Exists("Views/CartController/Index.cshtml"))
            {
                return View("~/Views/CartController/Index.cshtml", cart);
            }
            return View(cart);
        }

        // ==========================================
        // 2. ADD ITEM TO CART (GET & POST)
        // ==========================================
        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> AddToCart(int bookId, int quantity = 1)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId);
            if (book == null)
            {
                TempData["ErrorMessage"] = "Book not found.";
                return RedirectToAction("Index", "Books");
            }

            var cart = GetCartFromSession();
            var existingItem = cart.Items.FirstOrDefault(i => i.BookId == bookId);

            if (existingItem != null)
            {
                existingItem.Quantity += (quantity > 0 ? quantity : 1);
            }
            else
            {
                cart.Items.Add(new CartItemModel
                {
                    BookId = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    Price = book.Price,
                    CoverImageUrl = book.CoverImageUrl ?? "/images/default-book.png",
                    Quantity = (quantity > 0 ? quantity : 1)
                });
            }

            SaveCartToSession(cart);
            TempData["SuccessMessage"] = $"\"{book.Title}\" was added to your cart!";

            return RedirectToAction("Index");
        }

        // ==========================================
        // 3. UPDATE ITEM QUANTITY
        // ==========================================
        [AcceptVerbs("GET", "POST")]
        public IActionResult UpdateQuantity(int bookId, int quantity)
        {
            var cart = GetCartFromSession();
            var item = cart.Items.FirstOrDefault(i => i.BookId == bookId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Items.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                SaveCartToSession(cart);
            }

            return RedirectToAction("Index");
        }

        // ==========================================
        // 4. REMOVE ITEM FROM CART
        // ==========================================
        [AcceptVerbs("GET", "POST")]
        public IActionResult Remove(int bookId)
        {
            var cart = GetCartFromSession();
            var item = cart.Items.FirstOrDefault(i => i.BookId == bookId);
            if (item != null)
            {
                cart.Items.Remove(item);
                SaveCartToSession(cart);
                TempData["SuccessMessage"] = "Item removed from cart.";
            }

            return RedirectToAction("Index");
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult RemoveFromCart(int bookId)
        {
            return Remove(bookId);
        }

        // ==========================================
        // 5. CLEAR ALL ITEMS
        // ==========================================
        [AcceptVerbs("GET", "POST")]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartSessionKey);
            HttpContext.Session.SetInt32("CartCount", 0);
            TempData["SuccessMessage"] = "Your cart has been cleared.";
            return RedirectToAction("Index");
        }

        // ==========================================
        // 6. CHECKOUT PAGE (GET /Cart/Checkout)
        // ==========================================
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCartFromSession();
            if (cart.Items == null || !cart.Items.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty. Please add textbooks before checking out.";
                return RedirectToAction("Index");
            }

            decimal calculatedTotal = cart.Items.Sum(i => i.Quantity * i.Price);

            var model = new CheckoutViewModel
            {
                Cart = cart,
                TotalAmount = calculatedTotal,
                FullName = "Demo Student",
                Email = "student@edushelf.com",
                Phone = "01700000000",
                DeliveryAddress = "Campus Hall #4, Room 302",
                City = "Dhaka",
                PaymentMethod = "Cash on Delivery"
            };

            if (System.IO.File.Exists("Views/CartController/Checkout.cshtml"))
            {
                return View("~/Views/CartController/Checkout.cshtml", model);
            }
            return View(model);
        }

        // ==========================================
        // 7. PLACE ORDER (POST /Cart/PlaceOrder)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cart = GetCartFromSession();
            if (cart.Items == null || !cart.Items.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Index");
            }

            decimal calculatedTotal = cart.Items.Sum(i => i.Quantity * i.Price);

            try
            {
                // 1. Find existing user to associate with the order
                User? user = null;

                if (!string.IsNullOrWhiteSpace(model.Email))
                {
                    user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
                }

                if (user == null && User.Identity?.IsAuthenticated == true)
                {
                    var userEmail = User.Identity.Name;
                    user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
                }

                if (user == null)
                {
                    user = await _context.Users.FirstOrDefaultAsync();
                }

                if (user == null)
                {
                    user = new User
                    {
                        FullName = !string.IsNullOrWhiteSpace(model.FullName) ? model.FullName : "Demo Student",
                        Email = !string.IsNullOrWhiteSpace(model.Email) ? model.Email : $"student_{Guid.NewGuid().ToString("N")[..6]}@edushelf.com",
                        Phone = !string.IsNullOrWhiteSpace(model.Phone) ? model.Phone : "01700000000",
                        PasswordHash = "Student123!",
                        Role = "Student",
                        University = "University Campus",
                        Department = "Computer Science",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                }

                // 2. Validate book IDs
                var bookIds = cart.Items.Select(i => i.BookId).ToList();
                var validBookIds = await _context.Books
                    .Where(b => bookIds.Contains(b.Id))
                    .Select(b => b.Id)
                    .ToListAsync();

                // 3. Build Order
                var order = new Order
                {
                    UserId = user.Id,
                    OrderNumber = $"EDS-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                    TotalAmount = calculatedTotal,
                    PaymentMethod = !string.IsNullOrWhiteSpace(model.PaymentMethod) ? model.PaymentMethod : "Cash On Delivery",
                    Status = "Processing",
                    ShippingAddress = !string.IsNullOrWhiteSpace(model.DeliveryAddress)
                        ? $"{model.DeliveryAddress}, {model.City}".Trim().TrimEnd(',')
                        : "Campus Delivery, Student Hall",
                    ContactPhone = !string.IsNullOrWhiteSpace(model.Phone) ? model.Phone : "01700000000",
                    CreatedAt = DateTime.UtcNow
                };

                // 4. Attach Order Items
                foreach (var item in cart.Items)
                {
                    if (validBookIds.Contains(item.BookId))
                    {
                        order.OrderItems.Add(new OrderItem
                        {
                            BookId = item.BookId,
                            Quantity = item.Quantity > 0 ? item.Quantity : 1,
                            UnitPrice = item.Price
                        });
                    }
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // 5. Clear shopping cart session
                HttpContext.Session.Remove(CartSessionKey);
                HttpContext.Session.SetInt32("CartCount", 0);

                TempData["SuccessMessage"] = $"Thank you, {model.FullName ?? "Student"}! Your order #{order.OrderNumber} has been placed successfully.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                var error = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                if (ex.InnerException?.InnerException != null)
                {
                    error += " --> " + ex.InnerException.InnerException.Message;
                }

                return Content($"DATABASE ERROR: {error}\n\nStack: {ex.StackTrace}");
            }
        }

        // ==========================================
        // SESSION HELPER METHODS
        // ==========================================
        private CartViewModel GetCartFromSession()
        {
            var json = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(json))
            {
                return new CartViewModel { Items = new List<CartItemModel>() };
            }

            try
            {
                var cart = JsonSerializer.Deserialize<CartViewModel>(json);
                if (cart != null)
                {
                    cart.Items ??= new List<CartItemModel>();
                    return cart;
                }
            }
            catch
            {
                // Reset on corrupt JSON
            }

            return new CartViewModel { Items = new List<CartItemModel>() };
        }

        private void SaveCartToSession(CartViewModel cart)
        {
            var json = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, json);
            HttpContext.Session.SetInt32("CartCount", cart.TotalItems);
        }
    }
}