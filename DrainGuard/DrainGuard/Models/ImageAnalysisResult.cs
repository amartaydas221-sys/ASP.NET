using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class ImageAnalysisResult
    {
        [Key]
        public int AnalysisId { get; set; }

        public int ReportImageId { get; set; }
        public ReportImage? ReportImage { get; set; }

        public bool WaterloggingDetected { get; set; }

        [Range(0, 100)]
        public double WaterloggingConfidence { get; set; }

        public ReportSeverity EstimatedVisualSeverity { get; set; } = ReportSeverity.Medium;

        public bool DebrisDetected { get; set; }

        [StringLength(250)]
        public string DebrisIndicators { get; set; } = string.Empty;

        public bool NeedsHumanReview { get; set; } = true;

        [StringLength(500)]
        public string AnalysisSummary { get; set; } = string.Empty;

        [StringLength(100)]
        public string AnalyzerEngine { get; set; } = "DrainGuard Vision Heuristic v1";

        public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;
    }
}
