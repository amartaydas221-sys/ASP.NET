using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BookStore.Data.Entities;

namespace BookStore.Models
{
    // ==========================================
    // 1. LOGIN VIEW MODEL
    // ==========================================
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [Display(Name = "Student Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    // ==========================================
    // 2. REGISTER VIEW MODEL
    // ==========================================
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "University Email")]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }
        public string? PhoneNumber
        {
            get => Phone;
            set => Phone = value;
        }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string? University { get; set; }
        public string? Department { get; set; }
        public string? StudentIdNumber { get; set; }
    }

    // ==========================================
    // 3. PROFILE VIEW MODEL
    // ==========================================
    public class ProfileViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        // Fixes Line 23 error in Profile.cshtml
        public string? PhoneNumber
        {
            get => Phone;
            set => Phone = value;
        }

        public string? University { get; set; }

        public string? Department { get; set; }

        public string? StudentIdNumber { get; set; }

        public string? Semester { get; set; }

        public string? Bio { get; set; }

        public string? AvatarUrl { get; set; }

        public string Role { get; set; } = "Student";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Statistics
        public int TotalOrders { get; set; }

        // Fixes Line 37 error in Profile.cshtml
        public int ActiveListings { get; set; }
        public int ActiveResales
        {
            get => ActiveListings;
            set => ActiveListings = value;
        }

        public int WishlistCount { get; set; }
        public int CompletedQuizzes { get; set; }

        public List<Order> RecentOrders { get; set; } = new List<Order>();
        public List<ResaleBook> MyResaleBooks { get; set; } = new List<ResaleBook>();
        public List<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    }
}