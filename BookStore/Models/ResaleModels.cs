using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class CreateResaleViewModel
    {
        [Required(ErrorMessage = "Book title is required")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        public string Author { get; set; } = string.Empty;

        public string Edition { get; set; } = "1st Edition";

        [Required(ErrorMessage = "Condition is required")]
        public string Condition { get; set; } = "Good";

        [Required(ErrorMessage = "Asking price is required")]
        [Range(1, 100000, ErrorMessage = "Price must be greater than 0")]
        public decimal ResalePrice { get; set; }

        public decimal AskingPrice
        {
            get => ResalePrice;
            set => ResalePrice = value;
        }

        public decimal? OriginalPrice { get; set; }

        public string Location { get; set; } = "Main Campus";

        public string CampusLocation
        {
            get => Location;
            set => Location = value;
        }

        [Required(ErrorMessage = "Contact phone is required")]
        public string ContactPhone { get; set; } = string.Empty;

        public string? PreferredContactMethod { get; set; } = "Phone";

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
    }

    public class ResaleListViewModel
    {
        // Primary list
        public List<ResaleBook> ResaleBooks { get; set; } = new List<ResaleBook>();

        // All aliases supported so Model.Listings and Model.Books never fail
        public List<ResaleBook> Listings
        {
            get => ResaleBooks;
            set => ResaleBooks = value;
        }

        public List<ResaleBook> Books
        {
            get => ResaleBooks;
            set => ResaleBooks = value;
        }

        public string? SearchTerm { get; set; }
        public string? Search
        {
            get => SearchTerm;
            set => SearchTerm = value;
        }

        public string? SelectedCondition { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}