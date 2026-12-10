using DrainGuard.Models;

namespace DrainGuard.Services
{
    public record PriorityBreakdown(
        double WaterDepthScore,
        double RoadAccessibilityScore,
        double VerifiedReportScore,
        double DurationScore,
        double LocationImportanceScore,
        double DrainHealthBonus,
        double TotalScore,
        PriorityCategory Category,
        ReportSeverity SuggestedSeverity,
        int VerifiedDuplicateCount);

    public interface IPriorityService
    {
        PriorityBreakdown CalculatePriority(
            WaterloggingReport report,
            int verifiedDuplicateCount,
            double? locationImportanceOverride = null,
            double? linkedDrainHealthScore = null);

        PriorityCategory GetCategory(double score);
        ReportSeverity GetSeverityFromCategory(PriorityCategory category);
    }

    public class PriorityService : IPriorityService
    {
        public PriorityBreakdown CalculatePriority(
            WaterloggingReport report,
            int verifiedDuplicateCount,
            double? locationImportanceOverride = null,
            double? linkedDrainHealthScore = null)
        {
            double waterDepthScore = NormalizeWaterDepth(report.EstimatedWaterDepth, report.EstimatedDepthInches);
            double roadScore = NormalizeRoadAccessibility(report.RoadAccessibility);
            double verifiedReportScore = NormalizeVerifiedReports(verifiedDuplicateCount, report.IsVerified);
            double durationScore = NormalizeDuration(report.CreatedAt);
            double locationScore = Math.Clamp(locationImportanceOverride ?? report.LocationImportanceScore, 0, 100);

            double baseTotal =
                (0.30 * waterDepthScore) +
                (0.25 * roadScore) +
                (0.15 * verifiedReportScore) +
                (0.15 * durationScore) +
                (0.15 * locationScore);

            double healthBonus = 0;
            if (linkedDrainHealthScore.HasValue)
            {
                double inverseHealth = Math.Clamp(100 - linkedDrainHealthScore.Value, 0, 100);
                healthBonus = Math.Round((inverseHealth / 100.0) * 8.0, 1);
            }

            double total = Math.Round(Math.Clamp(baseTotal + healthBonus, 0, 100), 1);
            var category = GetCategory(total);
            var severity = GetSeverityFromCategory(category);

            return new PriorityBreakdown(
                Math.Round(waterDepthScore, 1),
                Math.Round(roadScore, 1),
                Math.Round(verifiedReportScore, 1),
                Math.Round(durationScore, 1),
                Math.Round(locationScore, 1),
                healthBonus,
                total,
                category,
                severity,
                verifiedDuplicateCount);
        }

        public PriorityCategory GetCategory(double score) => score switch
        {
            >= 80 => PriorityCategory.Critical,
            >= 60 => PriorityCategory.High,
            >= 40 => PriorityCategory.Medium,
            _ => PriorityCategory.Low
        };

        public ReportSeverity GetSeverityFromCategory(PriorityCategory category) => category switch
        {
            PriorityCategory.Critical => ReportSeverity.Critical,
            PriorityCategory.High => ReportSeverity.High,
            PriorityCategory.Medium => ReportSeverity.Medium,
            _ => ReportSeverity.Low
        };

        private static double NormalizeWaterDepth(WaterDepthLevel level, double? inches)
        {
            if (inches.HasValue && inches.Value > 0)
            {
                return inches.Value switch
                {
                    >= 30 => 100,
                    >= 18 => 85,
                    >= 10 => 65,
                    >= 4 => 40,
                    _ => 20
                };
            }

            return level switch
            {
                WaterDepthLevel.SevereFlood => 100,
                WaterDepthLevel.WaistDeep => 85,
                WaterDepthLevel.KneeDeep => 65,
                WaterDepthLevel.AnkleDeep => 35,
                _ => 30
            };
        }

        private static double NormalizeRoadAccessibility(RoadAccessibilityLevel accessibility) => accessibility switch
        {
            RoadAccessibilityLevel.Impassable => 100,
            RoadAccessibilityLevel.Difficult => 65,
            _ => 20
        };

        private static double NormalizeVerifiedReports(int verifiedDuplicates, bool isCurrentVerified)
        {
            int count = Math.Max(verifiedDuplicates, isCurrentVerified ? 1 : 0);
            return count switch
            {
                >= 5 => 100,
                4 => 85,
                3 => 70,
                2 => 55,
                1 => 35,
                _ => 15
            };
        }

        private static double NormalizeDuration(DateTime createdAtUtc)
        {
            double hours = Math.Max(0, (DateTime.UtcNow - createdAtUtc).TotalHours);
            return hours switch
            {
                >= 48 => 100,
                >= 24 => 85,
                >= 12 => 65,
                >= 4 => 45,
                >= 1 => 25,
                _ => 15
            };
        }
    }
}
