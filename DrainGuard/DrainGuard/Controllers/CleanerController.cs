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
    [Authorize(Roles = AppRoles.Cleaner)]
    public class CleanerController : Controller
    {
        private readonly DrainGuardDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapService _mapService;

        public CleanerController(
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
            var cleaner = await _userManager.Users
                .Include(u => u.CleaningTeam)
                .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

            if (cleaner == null) return Challenge();

            var query = _context.CleaningTasks
                .Include(t => t.Team)
                .Include(t => t.Report).ThenInclude(r => r!.Area)
                .Include(t => t.Report).ThenInclude(r => r!.Images)
                .AsQueryable();

            if (cleaner.CleaningTeamId.HasValue)
            {
                query = query.Where(t => t.TeamId == cleaner.CleaningTeamId.Value);
            }

            var tasks = await query
                .OrderByDescending(t => t.PriorityScore)
                .ThenBy(t => t.AssignedAt)
                .Select(t => new TaskSummaryViewModel
                {
                    TaskId = t.TaskId,
                    ReportId = t.ReportId,
                    AreaName = t.Report != null && t.Report.Area != null ? t.Report.Area.AreaName : "Dhaka",
                    Address = t.Report != null ? t.Report.Address : null,
                    Description = t.Report != null ? t.Report.Description : string.Empty,
                    TeamName = t.Team != null ? t.Team.TeamName : "Unassigned",
                    PriorityScore = t.PriorityScore,
                    Severity = t.Report != null ? t.Report.Severity : ReportSeverity.Medium,
                    Status = t.Status,
                    AssignedAt = t.AssignedAt,
                    TargetCompletionAt = t.TargetCompletionAt,
                    CompletedAt = t.CompletedAt,
                    Latitude = t.Report != null ? t.Report.Latitude : 23.8103,
                    Longitude = t.Report != null ? t.Report.Longitude : 90.4125,
                    IsSampleData = t.IsSampleData,
                    BlockerIssue = t.BlockerIssue,
                    ReportThumbnailPath = t.Report != null
                        ? t.Report.Images.OrderBy(i => i.UploadedAt).Select(i => i.ImagePath).FirstOrDefault()
                        : null,
                    GoogleMapsDirectionsUrl = _mapService.BuildGoogleMapsDirectionsUrl(
                        t.Report != null ? t.Report.Latitude : 23.8103,
                        t.Report != null ? t.Report.Longitude : 90.4125)
                })
                .ToListAsync();

            var vm = new CleanerDashboardViewModel
            {
                CleanerName = cleaner.FullName,
                TeamName = cleaner.CleaningTeam?.TeamName ?? "General Field Pool",
                AssignedCount = tasks.Count(t => t.Status == CleaningTaskStatus.Assigned || t.Status == CleaningTaskStatus.Rejected),
                InProgressCount = tasks.Count(t => t.Status == CleaningTaskStatus.InProgress),
                CompletedCount = tasks.Count(t => t.Status == CleaningTaskStatus.Completed || t.Status == CleaningTaskStatus.PendingVerification),
                Tasks = tasks
            };

            return View(vm);
        }
    }
}
