using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using RigCraft.Data;
using RigCraft.Data.Entities;
using RigCraft.Models;

namespace RigCraft.Controllers
{
    public class CheckoutController : Controller
    {
        private const string CartSessionKey = "RigCraft_Cart";
        private readonly RigCraftDbContext _context;

        public CheckoutController(RigCraftDbContext context)
        {
            _context = context;
        }

        // GET: /Checkout
        [HttpGet]
        public IActionResult Index()
        {
            var cart = GetCart();
            if (!cart.Any() && ViewBag.OrderPlaced != true)
            {
                return RedirectToAction("Index", "Cart");
            }

            var model = new CheckoutViewModel
            {
                OrderTotal = cart.Sum(i => i.TotalPrice),
                PaymentMethod = "Card",
                Items = cart
            };

            return View(model);
        }

        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cart = GetCart();
            model.Items = cart;
            model.OrderTotal = cart.Any() ? cart.Sum(i => i.TotalPrice) : model.OrderTotal;

            string finalPaymentMethod = model.PaymentMethod ?? "Card";
            string finalTransactionId = "";

            // Dynamic Validation based on chosen payment method
            if (model.PaymentMethod == "Card")
            {
                if (string.IsNullOrWhiteSpace(model.CardholderName))
                    ModelState.AddModelError(nameof(model.CardholderName), "Name on card is required.");
                if (string.IsNullOrWhiteSpace(model.CardNumber))
                    ModelState.AddModelError(nameof(model.CardNumber), "Card number is required.");
                if (string.IsNullOrWhiteSpace(model.ExpiryDate))
                    ModelState.AddModelError(nameof(model.ExpiryDate), "Expiry (MM/YY) is required.");
                if (string.IsNullOrWhiteSpace(model.Cvv))
                    ModelState.AddModelError(nameof(model.Cvv), "CVV is required.");

                var sanitized = (model.CardNumber ?? "").Replace(" ", "").Replace("-", "");
                var last4 = sanitized.Length >= 4 ? sanitized[^4..] : "0000";
                finalPaymentMethod = $"Credit/Debit Card (Ending in {last4})";
                finalTransactionId = "CARD-" + Guid.NewGuid().ToString("N")[..8].ToUpper();
            }
            else if (model.PaymentMethod == "bKash")
            {
                if (string.IsNullOrWhiteSpace(model.MfsMobileNumber) || model.MfsMobileNumber.Length < 11)
                    ModelState.AddModelError(nameof(model.MfsMobileNumber), "Valid 11-digit bKash number required (e.g. 017XXXXXXXX).");
                if (string.IsNullOrWhiteSpace(model.MfsTransactionId) || model.MfsTransactionId.Length < 6)
                    ModelState.AddModelError(nameof(model.MfsTransactionId), "Valid bKash TrxID is required (e.g. BL9A8X7K).");

                finalPaymentMethod = $"bKash (Wallet: {model.MfsMobileNumber})";
                finalTransactionId = model.MfsTransactionId?.Trim().ToUpper() ?? "";
            }
            else if (model.PaymentMethod == "Nagad")
            {
                if (string.IsNullOrWhiteSpace(model.MfsMobileNumber) || model.MfsMobileNumber.Length < 11)
                    ModelState.AddModelError(nameof(model.MfsMobileNumber), "Valid 11-digit Nagad number required (e.g. 018XXXXXXXX).");
                if (string.IsNullOrWhiteSpace(model.MfsTransactionId) || model.MfsTransactionId.Length < 6)
                    ModelState.AddModelError(nameof(model.MfsTransactionId), "Valid Nagad TxnID is required (e.g. 9J12K87L).");

                finalPaymentMethod = $"Nagad (Wallet: {model.MfsMobileNumber})";
                finalTransactionId = model.MfsTransactionId?.Trim().ToUpper() ?? "";
            }

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            // Exactly matches your Order.cs entity properties!
            var order = new Order
            {
                CustomerName = model.FullName,
                CustomerEmail = model.Email,
                PhoneNumber = model.PhoneNumber,
                ShippingAddress = $"{model.ShippingAddress}, {model.City} ({model.PostalCode})",
                PaymentMethod = finalPaymentMethod,
                TotalAmount = model.OrderTotal,
                OrderStatus = model.PaymentMethod == "Card" ? "Payment Confirmed (Card)" : $"Payment Under Review ({model.PaymentMethod})",
                CreatedAt = DateTime.UtcNow
            };

            foreach (var item in cart)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Clear Cart session
            HttpContext.Session.Remove(CartSessionKey);

            // Populate viewbags for confirmation receipt
            ViewBag.OrderPlaced = true;
            ViewBag.OrderId = order.OrderId;
            ViewBag.CustomerName = order.CustomerName;
            ViewBag.CustomerEmail = order.CustomerEmail;
            ViewBag.ShippingAddress = order.ShippingAddress;
            ViewBag.TotalAmount = order.TotalAmount;
            ViewBag.PaymentMethod = finalPaymentMethod;
            ViewBag.TransactionId = finalTransactionId;

            return View("Index", model);
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CartSessionKey);
            return json == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(json)!;
        }
    }
}