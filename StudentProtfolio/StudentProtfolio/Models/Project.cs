using System.ComponentModel.DataAnnotations;

namespace StudentProtfolio.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Project title is required")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Project description is required")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tech stack is required")]
        [Display(Name = "Technologies Used")]
        public string TechStack { get; set; } = string.Empty;

        [Url(ErrorMessage = "Must be a valid URL")]
        [Display(Name = "Project / Demo Link")]
        public string? ProjectUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}