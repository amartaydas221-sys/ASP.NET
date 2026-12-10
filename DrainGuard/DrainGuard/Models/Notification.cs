using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int? ReportId { get; set; }
        public int? TaskId { get; set; }
        public int? AreaId { get; set; }

        [StringLength(120)]
        public string Title { get; set; } = "DrainGuard Alert";

        public AlertLevel AlertLevel { get; set; } = AlertLevel.Info;

        public AlertType AlertType { get; set; } = AlertType.StatusUpdate;

        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
