using System.ComponentModel.DataAnnotations;

namespace RigCraft.Models
{
    public class CheckoutViewModel
    {
        // 1. Customer & Shipping Fields
        [Required(ErrorMessage = "Full Name is required")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Contact phone number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = null!;

        [Required(ErrorMessage = "Shipping address is required")]
        [Display(Name = "Street Address")]
        public string ShippingAddress { get; set; } = null!;

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "Postal Code is required")]
        [Display(Name = "Postal Code")]
        public string PostalCode { get; set; } = null!;

        // 2. Selected Payment Method: "Card", "bKash", "Nagad"
        [Required]
        public string PaymentMethod { get; set; } = "Card";

        // 3. Credit / Debit Card Fields
        public string? CardholderName { get; set; }
        public string? CardNumber { get; set; }
       
        public string? ExpiryDate { get; set; }
        public string? Cvv { get; set; }

        // 4. Mobile Financial Service (bKash & Nagad) Fields
        [Display(Name = "Mobile Number")]
        public string? MfsMobileNumber { get; set; }

        [Display(Name = "Transaction ID (TrxID)")]
        public string? MfsTransactionId { get; set; }

        // 5. Total & Items
        public decimal OrderTotal { get; set; }
        public List<CartItem> Items { get; set; } = new();
    }
}