using System.Text;
using DrainGuard.Data;
using DrainGuard.Models;
using DrainGuard.Services;
using DrainGuard.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrainGuard.Controllers
{
    public class IntelligenceController : Controller
    {
        private readonly DrainGuardDbContext _context;
        private readonly IWeatherService _weatherService;
        private readonly IRiskPredictionService _riskService;
        private readonly INotificationService _notificationService;

        public IntelligenceController(
            DrainGuardDbContext context,
            IWeatherService weatherService,
            IRiskPredictionService riskService,
            INotificationService notificationService)
        {
            _context = context;
            _weatherService = weatherService;
            _riskService = riskService;
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var vm = new IntelligenceDashboardViewModel
            {
                LatestWeather = await _weatherService.GetLatestObservationAsync(),
                AreaPredictions = await _riskService.GetLatestAreaPredictionsAsync(),
                Drains = await _context.Drains
                    .Include(d => d.Area)
                    .OrderBy(d => d.HealthScore)
                    .ToListAsync(),
                RecentRiskUpdates = await _context.RiskUpdateLogs
                    .Include(l => l.Area)
                    .OrderByDescending(l => l.UpdatedAt)
                    .Take(12)
                    .ToListAsync(),
                RecentImageAnalyses = await _context.ImageAnalysisResults
                    .Include(a => a.ReportImage).ThenInclude(ri => ri!.Report).ThenInclude(r => r!.Area)
                    .OrderByDescending(a => a.AnalyzedAt)
                    .Take(8)
                    .ToListAsync(),
                Areas = await _context.Areas.Where(a => a.IsActive).OrderBy(a => a.AreaName).ToListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Supervisor)]
        public async Task<IActionResult> SyncLiveWeather()
        {
            var obs = await _weatherService.SyncLiveDhakaWeatherAsync();
            await _riskService.RecalculateAllAreaRisksAsync($"Weather Sync ({obs.RainfallMmPerHour} mm/hr)");

            if (obs.IsHeavyRainAlert)
            {
                await _notificationService.BroadcastAreaAlertAsync(
                    null,
                    "Heavy Rainfall Warning (Dhaka)",
                    $"Dhaka rainfall reached {obs.RainfallMmPerHour} mm/hr (3h forecast: {obs.ForecastNext3HoursMm} mm). Avoid low-lying waterlogging zones.",
                    AlertLevel.Critical,
                    AlertType.HeavyRainRisk);
            }

            TempData["Success"] = $"Weather synced ({obs.Source}): {obs.RainfallMmPerHour} mm/hr. Dynamic risk scores recalculated for all pilot areas.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Supervisor)]
        public async Task<IActionResult> SimulateRainfall(int? areaId, double rainfallMmPerHour, double forecastNext3HoursMm, string condition)
        {
            var obs = await _weatherService.RecordManualRainfallAsync(areaId, rainfallMmPerHour, forecastNext3HoursMm, condition);
            await _riskService.RecalculateAllAreaRisksAsync($"Rainfall Gauge Update ({obs.RainfallMmPerHour} mm/hr)");

            if (obs.IsHeavyRainAlert)
            {
                await _notificationService.BroadcastAreaAlertAsync(
                    areaId,
                    "Heavy Rain & Waterlogging Alert",
                    $"Alert: {obs.RainfallMmPerHour} mm/hr rainfall recorded ({obs.WeatherCondition}). Risk predictions updated.",
                    AlertLevel.Critical,
                    AlertType.HeavyRainRisk);
            }

            TempData["Success"] = $"Recorded rainfall {obs.RainfallMmPerHour} mm/hr and triggered Dynamic Risk Update.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Supervisor)]
        public async Task<IActionResult> RecalculateRisk()
        {
            await _riskService.RecalculateAllAreaRisksAsync("Manual Dynamic Risk Recalculation");
            TempData["Success"] = "All Dhaka area risk predictions recalculated from live weather, drain health, and incident density.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Supervisor)]
        public async Task<IActionResult> BroadcastAlert(int? areaId, string title, string message, AlertLevel level)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "Please provide both alert title and message.";
                return RedirectToAction(nameof(Index));
            }

            int sentCount = await _notificationService.BroadcastAreaAlertAsync(areaId, title.Trim(), message.Trim(), level, AlertType.SystemBroadcast);
            TempData["Success"] = $"Alert broadcast sent to {sentCount} user(s).";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Supervisor)]
        public async Task<IActionResult> PolicyReport()
        {
            var vm = await BuildPolicyReportViewModelAsync();
            return View(vm);
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Supervisor)]
        public async Task<IActionResult> DownloadPolicyCsv()
        {
            var vm = await BuildPolicyReportViewModelAsync();
            var sb = new StringBuilder();
            sb.AppendLine("Section,Area,CityCorporation,Ward,TotalReports,ActiveCriticalHigh,CompletedTasks,AvgDrainHealth,RiskScore,RiskLevel");

            foreach (var area in vm.AreaSummaries)
            {
                sb.AppendLine($"AreaSummary,\"{area.AreaName}\",\"{area.CityCorporation}\",\"{area.WardNumber}\",{area.TotalReports},{area.ActiveCriticalOrHigh},{area.CompletedTasks},{area.AverageDrainHealth:F1},{area.CurrentRiskScore:F1},{area.RiskLevel}");
            }

            sb.AppendLine();
            sb.AppendLine("DrainCode,DrainName,Area,Condition,HealthScore,BlockageRiskFactor,LastCleanedUtc");
            foreach (var d in vm.PriorityDrains)
            {
                sb.AppendLine($"\"{d.ReferenceCode}\",\"{d.DrainName}\",\"{d.Area?.AreaName}\",{d.Condition},{d.HealthScore:F1},{d.BlockageRiskFactor:F1},{d.LastCleanedAt?.ToString("u") ?? "Never"}");
            }

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", $"DrainGuard_Policy_Report_{DateTime.UtcNow:yyyyMMdd_HHmm}.csv");
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Supervisor)]
        public async Task<IActionResult> DownloadPolicyBriefHtml()
        {
            var vm = await BuildPolicyReportViewModelAsync();
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><meta charset='utf-8'><title>DrainGuard BD Policy Report</title>");
            sb.AppendLine("<style>body{font-family:Segoe UI,Arial,sans-serif;margin:32px;color:#1e293b}h1,h2{color:#0b5d68}table{width:100%;border-collapse:collapse;margin:16px 0}th,td{border:1px solid #cbd5e1;padding:8px;text-align:left;font-size:13px}th{background:#f1f5f9}.kpi{display:inline-block;padding:10px 16px;border:1px solid #cbd5e1;border-radius:8px;margin-right:10px;margin-bottom:10px}</style></head><body>");
            sb.AppendLine($"<h1>DrainGuard BD - Urban Drainage &amp; Waterlogging Policy Brief</h1>");
            sb.AppendLine($"<p><strong>Generated (UTC):</strong> {vm.GeneratedAt:dd MMM yyyy HH:mm} | <strong>Prepared By:</strong> {System.Net.WebUtility.HtmlEncode(vm.GeneratedBy)}</p>");
            sb.AppendLine($"<div><span class='kpi'><strong>Total Reports:</strong> {vm.TotalReports}</span><span class='kpi'><strong>Verified:</strong> {vm.VerifiedReports}</span><span class='kpi'><strong>Completed Cleanings:</strong> {vm.CompletedCleanings}</span><span class='kpi'><strong>Avg Drain Health:</strong> {vm.AverageDrainHealthScore:F1}/100</span><span class='kpi'><strong>Avg Resolution:</strong> {vm.AverageResolutionHours:F1} hrs</span></div>");
            sb.AppendLine("<h2>Area Risk &amp; Operational Summary</h2><table><thead><tr><th>Area</th><th>City Corp</th><th>Ward</th><th>Reports</th><th>Active High/Crit</th><th>Completed</th><th>Avg Drain Health</th><th>Risk Score</th></tr></thead><tbody>");
            foreach (var a in vm.AreaSummaries)
            {
                sb.AppendLine($"<tr><td>{System.Net.WebUtility.HtmlEncode(a.AreaName)}</td><td>{System.Net.WebUtility.HtmlEncode(a.CityCorporation)}</td><td>{System.Net.WebUtility.HtmlEncode(a.WardNumber)}</td><td>{a.TotalReports}</td><td>{a.ActiveCriticalOrHigh}</td><td>{a.CompletedTasks}</td><td>{a.AverageDrainHealth:F1}/100</td><td>{a.CurrentRiskScore:F1} ({a.RiskLevel})</td></tr>");
            }
            sb.AppendLine("</tbody></table><h2>Policy Recommendations</h2><ul>");
            foreach (var rec in vm.PolicyRecommendations)
            {
                sb.AppendLine($"<li>{System.Net.WebUtility.HtmlEncode(rec)}</li>");
            }
            sb.AppendLine("</ul></body></html>");

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/html", $"DrainGuard_Policy_Brief_{DateTime.UtcNow:yyyyMMdd}.html");
        }

        private async Task<PolicyReportViewModel> BuildPolicyReportViewModelAsync()
        {
            var areas = await _context.Areas
                .Include(a => a.Drains)
                .Include(a => a.Reports).ThenInclude(r => r.CleaningTasks)
                .Where(a => a.IsActive)
                .ToListAsync();

            var predictions = (await _riskService.GetLatestAreaPredictionsAsync())
                .ToDictionary(p => p.AreaId, p => p);

            var completedTasks = await _context.CleaningTasks
                .Where(t => t.Status == CleaningTaskStatus.Completed && t.CompletedAt.HasValue)
                .ToListAsync();

            double avgResolutionHours = completedTasks.Any()
                ? completedTasks.Average(t => Math.Max(0, (t.CompletedAt!.Value - t.AssignedAt).TotalHours))
                : 0;

            var drains = await _context.Drains.Include(d => d.Area).OrderBy(d => d.HealthScore).ToListAsync();
            double avgDrainHealth = drains.Any() ? drains.Average(d => d.HealthScore) : 0;

            var summaries = areas.Select(a =>
            {
                predictions.TryGetValue(a.AreaId, out var pred);
                return new AreaPolicySummaryDto
                {
                    AreaName = a.AreaName,
                    CityCorporation = a.CityCorporation,
                    WardNumber = a.WardNumber,
                    TotalReports = a.Reports.Count,
                    ActiveCriticalOrHigh = a.Reports.Count(r =>
                        (r.PriorityCategory == PriorityCategory.Critical || r.PriorityCategory == PriorityCategory.High) &&
                        r.Status != ReportStatus.Completed && r.Status != ReportStatus.Rejected),
                    CompletedTasks = a.Reports.SelectMany(r => r.CleaningTasks).Count(t => t.Status == CleaningTaskStatus.Completed),
                    AverageDrainHealth = a.Drains.Any() ? a.Drains.Average(d => d.HealthScore) : 70,
                    CurrentRiskScore = pred?.RiskScore ?? 0,
                    RiskLevel = pred?.RiskLevel ?? RiskLevel.Low
                };
            }).OrderByDescending(s => s.CurrentRiskScore).ToList();

            var recs = new List<string>();
            var topRisk = summaries.FirstOrDefault();
            if (topRisk != null)
            {
                recs.Add($"Prioritize pre-monsoon desilting in {topRisk.AreaName} ({topRisk.WardNumber}) which currently exhibits the highest predicted risk ({topRisk.CurrentRiskScore:F1}/100 - {topRisk.RiskLevel}).");
            }
            var lowHealthDrains = drains.Where(d => d.HealthScore < 50).ToList();
            if (lowHealthDrains.Any())
            {
                recs.Add($"Schedule structural inspection & jetting for {lowHealthDrains.Count} low-health drains (< 50/100): {string.Join(", ", lowHealthDrains.Select(d => d.ReferenceCode))}.");
            }
            recs.Add("Enforce plastic-waste catchpit traps at market fronts (e.g., Mirpur-10 & Mohammadpur Tajmahal Road) to reduce recurring blockages.");
            recs.Add("Maintain pre-storm crew standby alerts whenever 3-hour Dhaka rainfall forecast exceeds 30 mm.");

            return new PolicyReportViewModel
            {
                GeneratedAt = DateTime.UtcNow,
                GeneratedBy = User.Identity?.Name ?? "Administrator",
                LatestWeather = await _weatherService.GetLatestObservationAsync(),
                TotalReports = await _context.WaterloggingReports.CountAsync(),
                VerifiedReports = await _context.WaterloggingReports.CountAsync(r => r.IsVerified),
                DuplicateReportsGrouped = await _context.WaterloggingReports.CountAsync(r => r.DuplicateGroupId != null),
                CompletedCleanings = completedTasks.Count,
                AverageDrainHealthScore = Math.Round(avgDrainHealth, 1),
                AverageResolutionHours = Math.Round(avgResolutionHours, 1),
                AreaSummaries = summaries,
                PriorityDrains = drains,
                PolicyRecommendations = recs
            };
        }
    }
}
