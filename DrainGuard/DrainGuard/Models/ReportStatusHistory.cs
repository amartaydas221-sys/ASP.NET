using System.ComponentModel.DataAnnotations;

namespace DrainGuard.Models
{
    public class ReportStatusHistory
    {
        [Key]
        public int HistoryId { get; set; }

        public int ReportId { get; set; }
        public WaterloggingReport? Report { get; set; }

        public ReportStatus PreviousStatus { get; set; }

        public ReportStatus NewStatus { get; set; }

        public string? ChangedById { get; set; }
        public ApplicationUser? ChangedBy { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
