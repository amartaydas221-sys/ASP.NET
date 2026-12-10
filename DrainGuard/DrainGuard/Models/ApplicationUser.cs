using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DrainGuard.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        public string RoleName { get; set; } = AppRoles.Citizen;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        public bool IsSampleData { get; set; }

        public int? CleaningTeamId { get; set; }
        public CleaningTeam? CleaningTeam { get; set; }

        public ICollection<WaterloggingReport> Reports { get; set; } = new List<WaterloggingReport>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
