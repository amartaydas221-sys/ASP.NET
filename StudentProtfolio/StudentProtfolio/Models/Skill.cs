using System.ComponentModel.DataAnnotations;

namespace StudentProtfolio.Models
{
    public class Skill
    {
        [Key]
        public int SkillId { get; set; }

        public int StudentId { get; set; }

        [Required(ErrorMessage = "Skill name is required")]
        [StringLength(100)]
        [Display(Name = "Skill Name")]
        public string SkillName { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = "Backend";

        [Required]
        [Display(Name = "Proficiency Level")]
        public string ProficiencyLevel { get; set; } = "Intermediate";

        [Range(10, 100, ErrorMessage = "Percentage must be between 10 and 100")]
        public int Percentage { get; set; } = 75;
    }
}