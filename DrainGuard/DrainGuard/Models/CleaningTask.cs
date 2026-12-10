using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class CleaningTask
    {
        [Key]
        public int TaskId { get; set; }

        public int ReportId { get; set; }
        public WaterloggingReport? Report { get; set; }

        public int TeamId { get; set; }
        public CleaningTeam? Team { get; set; }

        [Required]
        public string AssignedById { get; set; } = string.Empty;
        public ApplicationUser? AssignedBy { get; set; }

        [Range(0, 100)]
        public double PriorityScore { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public DateTime? TargetCompletionAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public CleaningTaskStatus Status { get; set; } = CleaningTaskStatus.Assigned;

        [StringLength(1500)]
        public string? CompletionNotes { get; set; }

        [StringLength(1000)]
        public string? BlockerIssue { get; set; }

        public string? VerifiedById { get; set; }
        public ApplicationUser? VerifiedBy { get; set; }

        public DateTime? VerifiedAt { get; set; }

        [StringLength(1000)]
        public string? VerificationNotes { get; set; }

        public bool IsSampleData { get; set; }

        public ICollection<TaskImage> TaskImages { get; set; } = new List<TaskImage>();
    }
}
