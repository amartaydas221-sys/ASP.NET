using System.ComponentModel.DataAnnotations;
using DrainGuard.Models;

namespace DrainGuard.ViewModels
{
    public class AdminFilterViewModel
    {
        public int? AreaId { get; set; }
        public ReportSeverity? Severity { get; set; }
        public ReportStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public bool OnlyUnassigned { get; set; }
    }

    public class AssignTaskViewModel
    {
        public int ReportId { get; set; }
        public string ReportSummary { get; set; } = string.Empty;
        public string AreaName { get; set; } = string.Empty;
        public double PriorityScore { get; set; }

        [Required]
        [Display(Name = "Assign Cleaning Team")]
        public int TeamId { get; set; }

        [Display(Name = "Target Completion (Hours from now)")]
        [Range(1, 168)]
        public int TargetHours { get; set; } = 8;

        public string? Notes { get; set; }

        public List<CleaningTeam> AvailableTeams { get; set; } = new();
    }

    public class OverridePriorityViewModel
    {
        public int ReportId { get; set; }

        [Range(0, 100)]
        public double LocationImportanceScore { get; set; }

        public WaterDepthLevel EstimatedWaterDepth { get; set; }
        public RoadAccessibilityLevel RoadAccessibility { get; set; }

        [Required, StringLength(300)]
        public string Reason { get; set; } = "Administrator review adjustment";
    }

    public class CreateTeamViewModel
    {
        [Required, StringLength(120)]
        public string TeamName { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string ContactNumber { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string AssignedZone { get; set; } = string.Empty;

        public string? SupervisorId { get; set; }
    }
}
