using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class PriorityScoreAudit
    {
        [Key]
        public int AuditId { get; set; }

        public int ReportId { get; set; }
        public WaterloggingReport? Report { get; set; }

        public double WaterDepthScore { get; set; }
        public double RoadAccessibilityScore { get; set; }
        public double VerifiedReportScore { get; set; }
        public double DurationScore { get; set; }
        public double LocationImportanceScore { get; set; }
        public double TotalScore { get; set; }
        public int DuplicateCount { get; set; }

        public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(300)]
        public string Reason { get; set; } = "Initial report calculation";
    }
}
