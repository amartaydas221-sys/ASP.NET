using DrainGuard.Data;
using DrainGuard.Models;
using DrainGuard.Services;
using DrainGuard.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrainGuard.Controllers
{
    [Authorize(Roles = AppRoles.Admin)]
    public class AdminController : Controller
    {
        private readonly DrainGuardDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPriorityService _priorityService;
        private readonly INotificationService _notificationService;
        private readonly IRiskPredictionService _riskService;

        public AdminController(
            DrainGuardDbContext context,
            UserManager<ApplicationUser> userManager,
            IPriorityService priorityService,
            INotificationService notificationService,
            IRiskPredictionService riskService)
        {
            _context = context;
            _userManager = userManager;
            _priorityService = priorityService;
            _notificationService = notificationService;
            _riskService = riskService;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard([FromQuery] AdminFilterViewModel filter)
        {
            var allReports = _context.WaterloggingReports
                .Include(r => r.Area)
                .Include(r => r.User)
                .Include(r => r.Images)
                .Include(r => r.CleaningTasks).ThenInclude(t => t.Team)
                .AsQueryable();

            var filtered = allReports;
            if (filter.AreaId.HasValue)
                filtered = filtered.Where(r => r.AreaId == filter.AreaId.Value);
            if (filter.Severity.HasValue)
                filtered = filtered.Where(r => r.Severity == filter.Severity.Value);
            if (filter.Status.HasValue)
                filtered = filtered.Where(r => r.Status == filter.Status.Value);
            if (filter.FromDate.HasValue)
                filtered = filtered.Where(r => r.CreatedAt >= filter.FromDate.Value.Date);
            if (filter.ToDate.HasValue)
                filtered = filtered.Where(r => r.CreatedAt <= filter.ToDate.Value.Date.AddDays(1));
            if (filter.OnlyUnassigned)
                filtered = filtered.Where(r => !r.CleaningTasks.Any() && r.Status != ReportStatus.Completed && r.Status != ReportStatus.Rejected);

            var queue = await filtered
                .OrderByDescending(r => r.PriorityScore)
                .ThenBy(r => r.CreatedAt)
                .Select(r => new ReportListItemViewModel
                {
                    ReportId = r.ReportId,
                    AreaName = r.Area != null ? r.Area.AreaName : "Dhaka",
                    WardNumber = r.Area != null ? r.Area.WardNumber : "",
                    Address = r.Address,
                    Description = r.Description,
                    Severity = r.Severity,
                    PriorityScore = r.PriorityScore,
                    PriorityCategory = r.PriorityCategory,
                    Status = r.Status,
                    IsVerified = r.IsVerified,
                    DuplicateGroupId = r.DuplicateGroupId,
                    Latitude = r.Latitude,
                    Longitude = r.Longitude,
                    CreatedAt = r.CreatedAt,
                    IsSampleData = r.IsSampleData,
                    ThumbnailPath = r.Images.OrderBy(i => i.UploadedAt).Select(i => i.ImagePath).FirstOrDefault(),
                    ReporterName = r.User != null ? r.User.FullName : "Citizen",
                    AssignedTeamName = r.CleaningTasks.OrderByDescending(t => t.AssignedAt).Select(t => t.Team != null ? t.Team.TeamName : null).FirstOrDefault(),
                    ActiveTaskId = r.CleaningTasks.OrderByDescending(t => t.AssignedAt).Select(t => (int?)t.TaskId).FirstOrDefault()
                })
                .ToListAsync();

            var areaCounts = await _context.WaterloggingReports
                .Include(r => r.Area)
                .GroupBy(r => r.Area != null ? r.Area.AreaName : "Other")
                .Select(g => new { Area = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Area, x => x.Count);

            var vm = new AdminDashboardViewModel
            {
                TotalReports = await _context.WaterloggingReports.CountAsync(),
                CriticalAndHighReports = await _context.WaterloggingReports.CountAsync(r =>
                    (r.PriorityCategory == PriorityCategory.Critical || r.PriorityCategory == PriorityCategory.High) &&
                    r.Status != ReportStatus.Completed && r.Status != ReportStatus.Rejected),
                UnassignedReports = await _context.WaterloggingReports.CountAsync(r =>
                    !r.CleaningTasks.Any() && r.Status != ReportStatus.Completed && r.Status != ReportStatus.Rejected),
                ActiveCleaningTeams = await _context.CleaningTeams.CountAsync(t => t.IsActive),
                CompletedTasks = await _context.CleaningTasks.CountAsync(t => t.Status == CleaningTaskStatus.Completed),
                PossibleDuplicatesCount = await _context.WaterloggingReports.CountAsync(r => r.DuplicateGroupId != null),
                Filter = filter,
                Areas = await _context.Areas.Where(a => a.IsActive).OrderBy(a => a.AreaName).ToListAsync(),
                Teams = await _context.CleaningTeams.Include(t => t.Supervisor).OrderBy(t => t.TeamName).ToListAsync(),
                PriorityQueue = queue,
                AreaReportCounts = areaCounts
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyReport(int reportId, bool approve = true, string? notes = null)
        {
            var report = await _context.WaterloggingReports
                .Include(r => r.Drain)
                .FirstOrDefaultAsync(r => r.ReportId == reportId);
            if (report == null) return NotFound();

            var admin = await _userManager.GetUserAsync(User);
            var previousStatus = report.Status;

            if (approve)
            {
                report.IsVerified = true;
                report.VerifiedAt = DateTime.UtcNow;
                if (report.Status == ReportStatus.Submitted)
                    report.Status = ReportStatus.Verified;

                int groupKey = report.DuplicateGroupId ?? report.ReportId;
                int verifiedDuplicates = await _context.WaterloggingReports.CountAsync(r =>
                    r.IsVerified && (r.ReportId == groupKey || r.DuplicateGroupId == groupKey));

                var breakdown = _priorityService.CalculatePriority(report, verifiedDuplicates, null, report.Drain?.HealthScore);
                report.PriorityScore = breakdown.TotalScore;
                report.PriorityCategory = breakdown.Category;
                report.Severity = breakdown.SuggestedSeverity;

                _context.PriorityScoreAudits.Add(new PriorityScoreAudit
                {
                    ReportId = report.ReportId,
                    WaterDepthScore = breakdown.WaterDepthScore,
                    RoadAccessibilityScore = breakdown.RoadAccessibilityScore,
                    VerifiedReportScore = breakdown.VerifiedReportScore,
                    DurationScore = breakdown.DurationScore,
                    LocationImportanceScore = breakdown.LocationImportanceScore,
                    TotalScore = breakdown.TotalScore,
                    DuplicateCount = verifiedDuplicates,
                    CalculatedAt = DateTime.UtcNow,
                    Reason = $"Admin verified report & refreshed priority (Drain health bonus +{breakdown.DrainHealthBonus})"
                });

                await _notificationService.NotifyUserAsync(
                    report.UserId,
                    $"Your report #{report.ReportId} has been verified by the City Corporation Administrator.",
                    report.ReportId,
                    null,
                    "Report Verified",
                    AlertLevel.Info,
                    AlertType.StatusUpdate,
                    report.AreaId);

                TempData["Success"] = $"Report #{report.ReportId} verified. Updated priority score: {report.PriorityScore}/100.";
            }
            else
            {
                report.IsVerified = false;
                report.Status = ReportStatus.Rejected;
                await _notificationService.NotifyUserAsync(
                    report.UserId,
                    $"Report #{report.ReportId} was closed/rejected during review. {notes}",
                    report.ReportId,
                    null,
                    "Report Closed",
                    AlertLevel.Warning,
                    AlertType.StatusUpdate,
                    report.AreaId);
                TempData["Success"] = $"Report #{report.ReportId} marked as Rejected.";
            }

            _context.ReportStatusHistories.Add(new ReportStatusHistory
            {
                ReportId = report.ReportId,
                PreviousStatus = previousStatus,
                NewStatus = report.Status,
                ChangedById = admin?.Id,
                ChangedAt = DateTime.UtcNow,
                Notes = notes ?? (approve ? "Report verified by administrator." : "Report rejected by administrator.")
            });

            await _context.SaveChangesAsync();
            await _riskService.RecalculateAllAreaRisksAsync($"Report #{report.ReportId} Review ({report.Status})");
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public async Task<IActionResult> AssignTask(int reportId)
        {
            var report = await _context.WaterloggingReports
                .Include(r => r.Area)
                .FirstOrDefaultAsync(r => r.ReportId == reportId);

            if (report == null) return NotFound();

            var vm = new AssignTaskViewModel
            {
                ReportId = report.ReportId,
                ReportSummary = report.Description,
                AreaName = report.Area?.AreaName ?? "Dhaka",
                PriorityScore = report.PriorityScore,
                AvailableTeams = await _context.CleaningTeams.Where(t => t.IsActive).OrderBy(t => t.TeamName).ToListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignTask(AssignTaskViewModel model)
        {
            var report = await _context.WaterloggingReports
                .Include(r => r.Area)
                .FirstOrDefaultAsync(r => r.ReportId == model.ReportId);
            if (report == null) return NotFound();

            var team = await _context.CleaningTeams
                .Include(t => t.Members)
                .FirstOrDefaultAsync(t => t.TeamId == model.TeamId && t.IsActive);

            if (team == null)
            {
                ModelState.AddModelError(nameof(model.TeamId), "Please select an active cleaning team.");
            }

            if (!ModelState.IsValid)
            {
                model.ReportSummary = report.Description;
                model.AreaName = report.Area?.AreaName ?? "Dhaka";
                model.PriorityScore = report.PriorityScore;
                model.AvailableTeams = await _context.CleaningTeams.Where(t => t.IsActive).ToListAsync();
                return View(model);
            }

            var admin = await _userManager.GetUserAsync(User);
            if (admin == null) return Challenge();

            var previousStatus = report.Status;
            report.IsVerified = true;
            report.VerifiedAt ??= DateTime.UtcNow;
            report.Status = ReportStatus.Assigned;
            team!.AvailabilityStatus = CrewAvailabilityStatus.Deployed;

            var task = new CleaningTask
            {
                ReportId = report.ReportId,
                TeamId = team.TeamId,
                AssignedById = admin.Id,
                PriorityScore = report.PriorityScore,
                AssignedAt = DateTime.UtcNow,
                TargetCompletionAt = DateTime.UtcNow.AddHours(model.TargetHours),
                Status = CleaningTaskStatus.Assigned,
                IsSampleData = false
            };

            _context.CleaningTasks.Add(task);
            await _context.SaveChangesAsync();

            _context.ReportStatusHistories.Add(new ReportStatusHistory
            {
                ReportId = report.ReportId,
                PreviousStatus = previousStatus,
                NewStatus = ReportStatus.Assigned,
                ChangedById = admin.Id,
                ChangedAt = DateTime.UtcNow,
                Notes = $"Task #{task.TaskId} assigned to {team.TeamName}. {model.Notes}".Trim()
            });
            await _context.SaveChangesAsync();

            await _notificationService.NotifyUserAsync(
                report.UserId,
                $"Cleaning team '{team.TeamName}' has been assigned to your report #{report.ReportId}.",
                report.ReportId,
                task.TaskId,
                "Crew Dispatched",
                AlertLevel.Info,
                AlertType.StatusUpdate,
                report.AreaId);

            foreach (var member in team.Members)
            {
                await _notificationService.NotifyUserAsync(
                    member.Id,
                    $"New cleaning task #{task.TaskId} assigned in {report.Area?.AreaName ?? "Dhaka"} (Priority {report.PriorityScore}/100).",
                    report.ReportId,
                    task.TaskId,
                    "New Field Assignment",
                    report.Severity == ReportSeverity.Critical ? AlertLevel.Critical : AlertLevel.Warning,
                    AlertType.StatusUpdate,
                    report.AreaId);
            }

            TempData["Success"] = $"Task #{task.TaskId} assigned to {team.TeamName}.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OverridePriority(OverridePriorityViewModel model)
        {
            var report = await _context.WaterloggingReports
                .Include(r => r.Drain)
                .FirstOrDefaultAsync(r => r.ReportId == model.ReportId);
            if (report == null) return NotFound();

            report.LocationImportanceScore = Math.Clamp(model.LocationImportanceScore, 0, 100);
            report.EstimatedWaterDepth = model.EstimatedWaterDepth;
            report.RoadAccessibility = model.RoadAccessibility;

            int groupKey = report.DuplicateGroupId ?? report.ReportId;
            int verifiedDuplicates = await _context.WaterloggingReports.CountAsync(r =>
                r.IsVerified && (r.ReportId == groupKey || r.DuplicateGroupId == groupKey));

            var breakdown = _priorityService.CalculatePriority(report, verifiedDuplicates, report.LocationImportanceScore, report.Drain?.HealthScore);
            report.PriorityScore = breakdown.TotalScore;
            report.PriorityCategory = breakdown.Category;
            report.Severity = breakdown.SuggestedSeverity;

            _context.PriorityScoreAudits.Add(new PriorityScoreAudit
            {
                ReportId = report.ReportId,
                WaterDepthScore = breakdown.WaterDepthScore,
                RoadAccessibilityScore = breakdown.RoadAccessibilityScore,
                VerifiedReportScore = breakdown.VerifiedReportScore,
                DurationScore = breakdown.DurationScore,
                LocationImportanceScore = breakdown.LocationImportanceScore,
                TotalScore = breakdown.TotalScore,
                DuplicateCount = verifiedDuplicates,
                CalculatedAt = DateTime.UtcNow,
                Reason = model.Reason
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Report #{report.ReportId} priority recalculated to {report.PriorityScore}/100 ({report.PriorityCategory}).";
            return RedirectToAction("Details", "Report", new { id = report.ReportId });
        }

        [HttpGet]
        public async Task<IActionResult> Teams()
        {
            var teams = await _context.CleaningTeams
                .Include(t => t.Supervisor)
                .Include(t => t.Members)
                .Include(t => t.Tasks)
                .OrderBy(t => t.TeamName)
                .ToListAsync();

            var supervisors = await _userManager.GetUsersInRoleAsync(AppRoles.Supervisor);
            ViewBag.Supervisors = supervisors;
            return View(teams);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTeam(CreateTeamViewModel model, string? vehicleCode, int capacityPerShift = 4)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please provide valid team name, zone, and contact number.";
                return RedirectToAction(nameof(Teams));
            }

            _context.CleaningTeams.Add(new CleaningTeam
            {
                TeamName = model.TeamName.Trim(),
                ContactNumber = model.ContactNumber.Trim(),
                AssignedZone = model.AssignedZone.Trim(),
                VehicleCode = string.IsNullOrWhiteSpace(vehicleCode) ? null : vehicleCode.Trim(),
                CapacityPerShift = Math.Clamp(capacityPerShift, 1, 25),
                AvailabilityStatus = CrewAvailabilityStatus.Available,
                SupervisorId = string.IsNullOrWhiteSpace(model.SupervisorId) ? null : model.SupervisorId,
                IsActive = true,
                IsSampleData = false
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Cleaning team '{model.TeamName}' created.";
            return RedirectToAction(nameof(Teams));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTeamStatus(int teamId, CrewAvailabilityStatus availabilityStatus)
        {
            var team = await _context.CleaningTeams.FindAsync(teamId);
            if (team == null) return NotFound();

            team.AvailabilityStatus = availabilityStatus;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Crew '{team.TeamName}' status updated to {availabilityStatus}.";
            return RedirectToAction(nameof(Teams));
        }
    }
}
