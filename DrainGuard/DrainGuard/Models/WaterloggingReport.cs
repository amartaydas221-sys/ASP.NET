using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class WaterloggingReport
    {
        [Key]
        public int ReportId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int AreaId { get; set; }
        public Area? Area { get; set; }

        public int? DrainId { get; set; }
        public Drain? Drain { get; set; }

        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Range(-180, 180)]
        public double Longitude { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [Required]
        [StringLength(1500)]
        public string Description { get; set; } = string.Empty;

        public WaterDepthLevel EstimatedWaterDepth { get; set; } = WaterDepthLevel.Unknown;

        [Range(0, 120)]
        public double? EstimatedDepthInches { get; set; }

        public RoadAccessibilityLevel RoadAccessibility { get; set; } = RoadAccessibilityLevel.Passable;

        [Range(0, 100)]
        public double LocationImportanceScore { get; set; } = 50;

        public ReportSeverity Severity { get; set; } = ReportSeverity.Medium;

        [Range(0, 100)]
        public double PriorityScore { get; set; }

        public PriorityCategory PriorityCategory { get; set; } = PriorityCategory.Medium;

        public ReportStatus Status { get; set; } = ReportStatus.Submitted;

        public bool IsVerified { get; set; }

        public int? DuplicateGroupId { get; set; }

        public bool LocationConsentGiven { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? VerifiedAt { get; set; }

        public bool IsSampleData { get; set; }

        public ICollection<ReportImage> Images { get; set; } = new List<ReportImage>();
        public ICollection<CleaningTask> CleaningTasks { get; set; } = new List<CleaningTask>();
        public ICollection<ReportStatusHistory> StatusHistory { get; set; } = new List<ReportStatusHistory>();
        public ICollection<PriorityScoreAudit> PriorityAudits { get; set; } = new List<PriorityScoreAudit>();
    }
}
