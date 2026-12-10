using DrainGuard.Data;
using DrainGuard.Models;
using Microsoft.EntityFrameworkCore;

namespace DrainGuard.Services
{
    public interface IRiskPredictionService
    {
        Task<List<WaterloggingRiskPrediction>> RecalculateAllAreaRisksAsync(string triggerEvent);
        Task<List<WaterloggingRiskPrediction>> GetLatestAreaPredictionsAsync();
        RiskLevel ClassifyRisk(double score);
        Task RefreshDrainHealthAfterCleaningAsync(int drainId);
    }

    public class RiskPredictionService : IRiskPredictionService
    {
        private readonly DrainGuardDbContext _context;
        private readonly IWeatherService _weatherService;

        public RiskPredictionService(DrainGuardDbContext context, IWeatherService weatherService)
        {
            _context = context;
            _weatherService = weatherService;
        }

        public RiskLevel ClassifyRisk(double score) => score switch
        {
            >= 78 => RiskLevel.Critical,
            >= 58 => RiskLevel.High,
            >= 36 => RiskLevel.Medium,
            _ => RiskLevel.Low
        };

        public async Task<List<WaterloggingRiskPrediction>> GetLatestAreaPredictionsAsync()
        {
            var latestIds = await _context.WaterloggingRiskPredictions
                .GroupBy(p => p.AreaId)
                .Select(g => g.OrderByDescending(x => x.PredictedAt).Select(x => x.PredictionId).FirstOrDefault())
                .ToListAsync();

            return await _context.WaterloggingRiskPredictions
                .Include(p => p.Area)
                .Include(p => p.Drain)
                .Where(p => latestIds.Contains(p.PredictionId))
                .OrderByDescending(p => p.RiskScore)
                .ToListAsync();
        }

        public async Task<List<WaterloggingRiskPrediction>> RecalculateAllAreaRisksAsync(string triggerEvent)
        {
            var areas = await _context.Areas
                .Include(a => a.Drains)
                .Include(a => a.Reports)
                .Where(a => a.IsActive)
                .ToListAsync();

            var globalWeather = await _weatherService.GetLatestObservationAsync();
            var previousPredictions = await GetLatestAreaPredictionsAsync();
            var prevByArea = previousPredictions.ToDictionary(p => p.AreaId, p => p.RiskScore);

            var results = new List<WaterloggingRiskPrediction>();
            var historyCutoff = DateTime.UtcNow.AddDays(-30);

            foreach (var area in areas)
            {
                var areaWeather = await _weatherService.GetLatestObservationAsync(area.AreaId) ?? globalWeather;
                double rainRate = areaWeather?.RainfallMmPerHour ?? 0;
                double forecast3h = areaWeather?.ForecastNext3HoursMm ?? 0;

                double rainfallScore = Math.Clamp((rainRate * 2.2) + (forecast3h * 0.9), 0, 100);

                double avgDrainHealth = area.Drains.Any()
                    ? area.Drains.Average(d => d.HealthScore)
                    : 70.0;
                double drainInverseScore = Math.Clamp(100.0 - avgDrainHealth, 0, 100);
                var weakestDrain = area.Drains.OrderBy(d => d.HealthScore).FirstOrDefault();

                int historicCount = area.Reports.Count(r => r.CreatedAt >= historyCutoff);
                double historyScore = Math.Clamp(historicCount * 16.0, 0, 100);

                var activeReports = area.Reports
                    .Where(r => r.Status != ReportStatus.Completed && r.Status != ReportStatus.Rejected)
                    .ToList();
                double activeScore = activeReports.Any()
                    ? Math.Clamp(activeReports.Average(r => r.PriorityScore) * 0.8 + activeReports.Count * 8, 0, 100)
                    : 10.0;

                double totalRisk = Math.Round(Math.Clamp(
                    (0.35 * rainfallScore) +
                    (0.25 * drainInverseScore) +
                    (0.20 * historyScore) +
                    (0.20 * activeScore), 0, 100), 1);

                var level = ClassifyRisk(totalRisk);

                string explanation = $"Rainfall: {rainRate:F1} mm/hr (3h fcst {forecast3h:F1} mm); " +
                                     $"Avg Drain Health: {avgDrainHealth:F0}/100; " +
                                     $"30-day Reports: {historicCount}; Active Issues: {activeReports.Count}.";

                var prediction = new WaterloggingRiskPrediction
                {
                    AreaId = area.AreaId,
                    DrainId = weakestDrain?.DrainId,
                    RiskScore = totalRisk,
                    RiskLevel = level,
                    RainfallContribution = Math.Round(0.35 * rainfallScore, 1),
                    DrainHealthContribution = Math.Round(0.25 * drainInverseScore, 1),
                    HistoricalDensityContribution = Math.Round(0.20 * historyScore, 1),
                    ActiveIncidentsContribution = Math.Round(0.20 * activeScore, 1),
                    Explanation = explanation,
                    PredictedAt = DateTime.UtcNow,
                    ValidUntil = DateTime.UtcNow.AddHours(3),
                    IsSampleData = false
                };

                _context.WaterloggingRiskPredictions.Add(prediction);
                results.Add(prediction);

                double prevScore = prevByArea.TryGetValue(area.AreaId, out var prev) ? prev : totalRisk;
                if (Math.Abs(totalRisk - prevScore) >= 0.5 || !prevByArea.ContainsKey(area.AreaId))
                {
                    _context.RiskUpdateLogs.Add(new RiskUpdateLog
                    {
                        AreaId = area.AreaId,
                        PreviousRiskScore = prevScore,
                        NewRiskScore = totalRisk,
                        TriggerEvent = triggerEvent,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();
            return results;
        }

        public async Task RefreshDrainHealthAfterCleaningAsync(int drainId)
        {
            var drain = await _context.Drains.FirstOrDefaultAsync(d => d.DrainId == drainId);
            if (drain == null) return;

            drain.Condition = DrainCondition.Good;
            drain.HealthScore = Math.Min(100, Math.Max(drain.HealthScore + 30, 85));
            drain.BlockageRiskFactor = Math.Round(100 - drain.HealthScore, 1);
            drain.LastCleanedAt = DateTime.UtcNow;
            drain.LastInspectionDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}
