using StudentProtfolio  .Models;
using System.ComponentModel.DataAnnotations;

namespace StudentProtfolio.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, MinimumLength = 3)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Professional headline is required")]
        [StringLength(150)]
        [Display(Name = "Headline / Title")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "About Me")]
        public string? AboutMe { get; set; }

        [Phone]
        public string? Phone { get; set; }
        public string? Address { get; set; }

        [Url(ErrorMessage = "Must be a valid URL")]
        public string? GithubUrl { get; set; }

        [Url(ErrorMessage = "Must be a valid URL")]
        public string? LinkedinUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties (Module 7.5)
        public List<Skill> Skills { get; set; } = new();
        public List<Project> Projects { get; set; } = new();
        public List<Message> Messages { get; set; } = new();
    }
}