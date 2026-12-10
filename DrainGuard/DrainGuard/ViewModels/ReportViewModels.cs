using System.ComponentModel.DataAnnotations;
using DrainGuard.Models;

namespace DrainGuard.ViewModels
{
    public class CreateReportViewModel
    {
        [Required(ErrorMessage = "Please select a Dhaka area.")]
        [Display(Name = "Dhaka Area")]
        public int AreaId { get; set; }

        [Required]
        [Range(23.60, 23.98, ErrorMessage = "Latitude must be inside Dhaka bounds (23.60 - 23.98).")]
        public double Latitude { get; set; } = 23.8103;

        [Required]
        [Range(90.28, 90.56, ErrorMessage = "Longitude must be inside Dhaka bounds (90.28 - 90.56).")]
        public double Longitude { get; set; } = 90.4125;

        [StringLength(250)]
        [Display(Name = "Street / Landmark Address")]
        public string? Address { get; set; }

        [Required, StringLength(1500, MinimumLength = 10)]
        [Display(Name = "Problem Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Estimated Water Depth")]
        public WaterDepthLevel EstimatedWaterDepth { get; set; } = WaterDepthLevel.KneeDeep;

        [Range(0, 120)]
        [Display(Name = "Approx. Depth (inches, optional)")]
        public double? EstimatedDepthInches { get; set; }

        [Display(Name = "Road Accessibility")]
        public RoadAccessibilityLevel RoadAccessibility { get; set; } = RoadAccessibilityLevel.Difficult;

        [Range(0, 100)]
        [Display(Name = "Location Public Importance (0-100)")]
        public double LocationImportanceScore { get; set; } = 70;

        [Display(Name = "I consent to sharing this GPS location & uploaded photos with Dhaka drainage authorities for maintenance.")]
        public bool LocationConsentGiven { get; set; } = true;

        [Display(Name = "Upload Photographs (up to 5 images: JPG, PNG, WebP)")]
        public List<IFormFile>? Photos { get; set; }

        public List<Area> AvailableAreas { get; set; } = new();
    }

    public class ReportListItemViewModel
    {
        public int ReportId { get; set; }
        public string AreaName { get; set; } = string.Empty;
        public string WardNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string Description { get; set; } = string.Empty;
        public ReportSeverity Severity { get; set; }
        public double PriorityScore { get; set; }
        public PriorityCategory PriorityCategory { get; set; }
        public ReportStatus Status { get; set; }
        public bool IsVerified { get; set; }
        public int? DuplicateGroupId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsSampleData { get; set; }
        public string? ThumbnailPath { get; set; }
        public string ReporterName { get; set; } = string.Empty;
        public string? AssignedTeamName { get; set; }
        public int? ActiveTaskId { get; set; }
    }

    public class NearbyReportViewModel
    {
        public int ReportId { get; set; }
        public string AreaName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string Description { get; set; } = string.Empty;
        public ReportSeverity Severity { get; set; }
        public ReportStatus Status { get; set; }
        public double PriorityScore { get; set; }
        public double DistanceMeters { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsSampleData { get; set; }
    }

    public class ReportDetailsViewModel
    {
        public WaterloggingReport Report { get; set; } = null!;
        public CleaningTask? LatestTask { get; set; }
        public PriorityScoreAudit? LatestPriorityAudit { get; set; }
        public List<WaterloggingReport> PossibleDuplicates { get; set; } = new();
        public string GoogleMapsDirectionsUrl { get; set; } = string.Empty;
    }
}
