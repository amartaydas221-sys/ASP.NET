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
    [Authorize(Roles = AppRoles.Supervisor + "," + AppRoles.Admin)]
    public class SupervisorController : Controller
    {
        private readonly DrainGuardDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapService _mapService;

        public SupervisorController(
            DrainGuardDbContext context,
            UserManager<ApplicationUser> userManager,
            IMapService mapService)
        {
            _context = context;
            _userManager = userManager;
            _mapService = mapService;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var supervisor = await _userManager.GetUserAsync(User);
            if (supervisor == null) return Challenge();

            var allTasks = await _context.CleaningTasks
                .Include(t => t.Team)
                .Include(t => t.Report).ThenInclude(r => r!.Area)
                .Include(t => t.Report).ThenInclude(r => r!.Images)
                .OrderByDescending(t => t.PriorityScore)
                .ToListAsync();

            TaskSummaryViewModel MapSummary(CleaningTask t) => new()
            {
                TaskId = t.TaskId,
                ReportId = t.ReportId,
                AreaName = t.Report?.Area?.AreaName ?? "Dhaka",
                Address = t.Report?.Address,
                Description = t.Report?.Description ?? "",
                TeamName = t.Team?.TeamName ?? "Team",
                PriorityScore = t.PriorityScore,
                Severity = t.Report?.Severity ?? ReportSeverity.Medium,
                Status = t.Status,
                AssignedAt = t.AssignedAt,
                TargetCompletionAt = t.TargetCompletionAt,
                CompletedAt = t.CompletedAt,
                Latitude = t.Report?.Latitude ?? 23.8103,
                Longitude = t.Report?.Longitude ?? 90.4125,
                IsSampleData = t.IsSampleData,
                BlockerIssue = t.BlockerIssue,
                ReportThumbnailPath = t.Report?.Images.OrderBy(i => i.UploadedAt).Select(i => i.ImagePath).FirstOrDefault(),
                GoogleMapsDirectionsUrl = _mapService.BuildGoogleMapsDirectionsUrl(
                    t.Report?.Latitude ?? 23.8103,
                    t.Report?.Longitude ?? 90.4125)
            };

            var pending = allTasks.Where(t => t.Status == CleaningTaskStatus.PendingVerification).Select(MapSummary).ToList();
            var overdueOrBlocked = allTasks.Where(t =>
                    t.Status == CleaningTaskStatus.Blocked ||
                    t.Status == CleaningTaskStatus.Escalated ||
                    (t.TargetCompletionAt.HasValue && t.TargetCompletionAt.Value < DateTime.UtcNow && t.Status != CleaningTaskStatus.Completed))
                .Select(MapSummary)
                .ToList();
            var completed = allTasks.Where(t => t.Status == CleaningTaskStatus.Completed)
                .OrderByDescending(t => t.VerifiedAt ?? t.CompletedAt)
                .Take(10)
                .Select(MapSummary)
                .ToList();

            var teams = await _context.CleaningTeams.Include(t => t.Tasks).Where(t => t.IsActive).ToListAsync();
            var workloads = teams.Select(team => new TeamWorkloadDto
            {
                TeamId = team.TeamId,
                TeamName = team.TeamName,
                AssignedZone = team.AssignedZone,
                ActiveTasks = team.Tasks.Count(t => t.Status == CleaningTaskStatus.Assigned || t.Status == CleaningTaskStatus.InProgress || t.Status == CleaningTaskStatus.Rejected),
                PendingVerification = team.Tasks.Count(t => t.Status == CleaningTaskStatus.PendingVerification),
                CompletedTasks = team.Tasks.Count(t => t.Status == CleaningTaskStatus.Completed)
            }).ToList();

            var vm = new SupervisorDashboardViewModel
            {
                SupervisorName = supervisor.FullName,
                PendingVerificationCount = pending.Count,
                OverdueOrBlockedCount = overdueOrBlocked.Count,
                ActiveTeamsCount = teams.Count,
                CompletedThisWeekCount = allTasks.Count(t => t.Status == CleaningTaskStatus.Completed && (t.VerifiedAt ?? t.CompletedAt) >= DateTime.UtcNow.AddDays(-7)),
                PendingVerificationTasks = pending,
                OverdueOrBlockedTasks = overdueOrBlocked,
                RecentCompletedTasks = completed,
                TeamWorkloads = workloads
            };

            return View(vm);
        }
    }
}
