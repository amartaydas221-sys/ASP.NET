using System.ComponentModel.DataAnnotations;
using DrainGuard.Models;

namespace DrainGuard.ViewModels
{
    public class TaskSummaryViewModel
    {
        public int TaskId { get; set; }
        public int ReportId { get; set; }
        public string AreaName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string Description { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public double PriorityScore { get; set; }
        public ReportSeverity Severity { get; set; }
        public CleaningTaskStatus Status { get; set; }
        public DateTime AssignedAt { get; set; }
        public DateTime? TargetCompletionAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsOverdue => TargetCompletionAt.HasValue &&
                                 TargetCompletionAt.Value < DateTime.UtcNow &&
                                 Status != CleaningTaskStatus.Completed;
        public bool IsSampleData { get; set; }
        public string? ReportThumbnailPath { get; set; }
        public string? BlockerIssue { get; set; }
        public string GoogleMapsDirectionsUrl { get; set; } = string.Empty;
    }

    public class TaskDetailsViewModel
    {
        public CleaningTask Task { get; set; } = null!;
        public string GoogleMapsDirectionsUrl { get; set; } = string.Empty;
        public UpdateTaskProgressViewModel ProgressForm { get; set; } = new();
        public VerifyTaskViewModel VerifyForm { get; set; } = new();
    }

    public class UpdateTaskProgressViewModel
    {
        public int TaskId { get; set; }

        [Required]
        public CleaningTaskStatus NewStatus { get; set; }

        [StringLength(1500)]
        [Display(Name = "Completion / Progress Notes")]
        public string? CompletionNotes { get; set; }

        [StringLength(1000)]
        [Display(Name = "Blocker / Field Issue (if any)")]
        public string? BlockerIssue { get; set; }

        public TaskImageType ImageType { get; set; } = TaskImageType.After;

        [Display(Name = "Upload Before / After / Evidence Photographs")]
        public List<IFormFile>? Photos { get; set; }
    }

    public class VerifyTaskViewModel
    {
        public int TaskId { get; set; }
        public bool Approve { get; set; } = true;
        public bool Escalate { get; set; }

        [StringLength(1000)]
        [Display(Name = "Verification / Escalation Notes")]
        public string? VerificationNotes { get; set; }
    }
}
