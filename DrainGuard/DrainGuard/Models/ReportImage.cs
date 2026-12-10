using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class ReportImage
    {
        [Key]
        public int ImageId { get; set; }

        public int ReportId { get; set; }
        public WaterloggingReport? Report { get; set; }

        [Required]
        [StringLength(300)]
        public string ImagePath { get; set; } = string.Empty;

        [StringLength(150)]
        public string? OriginalFileName { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public ImageAnalysisResult? AnalysisResult { get; set; }
    }
}
