using DrainGuard.Models;

namespace DrainGuard.ViewModels
{
    public class IntelligenceDashboardViewModel
    {
        public WeatherObservation? LatestWeather { get; set; }
        public List<WaterloggingRiskPrediction> AreaPredictions { get; set; } = new();
        public List<Drain> Drains { get; set; } = new();
        public List<RiskUpdateLog> RecentRiskUpdates { get; set; } = new();
        public List<ImageAnalysisResult> RecentImageAnalyses { get; set; } = new();
        public List<Area> Areas { get; set; } = new();
    }

    public class PolicyReportViewModel
    {
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public string GeneratedBy { get; set; } = "DrainGuard BD System";
        public WeatherObservation? LatestWeather { get; set; }
        public int TotalReports { get; set; }
        public int VerifiedReports { get; set; }
        public int DuplicateReportsGrouped { get; set; }
        public int CompletedCleanings { get; set; }
        public double AverageDrainHealthScore { get; set; }
        public double AverageResolutionHours { get; set; }
        public List<AreaPolicySummaryDto> AreaSummaries { get; set; } = new();
        public List<Drain> PriorityDrains { get; set; } = new();
        public List<string> PolicyRecommendations { get; set; } = new();
    }

    public class AreaPolicySummaryDto
    {
        public string AreaName { get; set; } = string.Empty;
        public string CityCorporation { get; set; } = string.Empty;
        public string WardNumber { get; set; } = string.Empty;
        public int TotalReports { get; set; }
        public int ActiveCriticalOrHigh { get; set; }
        public int CompletedTasks { get; set; }
        public double AverageDrainHealth { get; set; }
        public double CurrentRiskScore { get; set; }
        public RiskLevel RiskLevel { get; set; }
    }
}
