using System.Collections.Generic;
using System.Linq;

namespace BookStore.Models
{
    public class CartItemModel
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public decimal Price { get; set; }
        public string? CoverImageUrl { get; set; }

        // Alias for ImageUrl so Index.cshtml line 47 works
        public string? ImageUrl
        {
            get => !string.IsNullOrEmpty(CoverImageUrl) ? CoverImageUrl : "/images/default-book.png";
            set => CoverImageUrl = value;
        }

        public int Quantity { get; set; } = 1;
        public decimal Total => Price * Quantity;
    }

    public class CartViewModel
    {
        public List<CartItemModel> Items { get; set; } = new List<CartItemModel>();
        public decimal SubTotal => Items?.Sum(i => i.Price * i.Quantity) ?? 0m;
        public decimal DeliveryFee { get; set; } = 0m;

        public decimal TotalAmount
        {
            get => SubTotal + DeliveryFee;
            set { }
        }
        public decimal GrandTotal => TotalAmount;
        public decimal Total => TotalAmount;
        public int TotalItems => Items?.Sum(i => i.Quantity) ?? 0;
    }

    public class CheckoutViewModel
    {
        public CartViewModel? Cart { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal GrandTotal
        {
            get => TotalAmount;
            set => TotalAmount = value;
        }
        public decimal Total
        {
            get => TotalAmount;
            set => TotalAmount = value;
        }

        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? ShippingAddress { get; set; }
        public string? City { get; set; }
        public string? PaymentMethod { get; set; }
        public string? TransactionId { get; set; }
    }
}