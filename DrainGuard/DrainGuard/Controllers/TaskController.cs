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
    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Supervisor + "," + AppRoles.Cleaner)]
    public class TaskController : Controller
    {
        private readonly DrainGuardDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IImageService _imageService;
        private readonly IMapService _mapService;
        private readonly INotificationService _notificationService;
        private readonly IRiskPredictionService _riskService;

        public TaskController(
            DrainGuardDbContext context,
            UserManager<ApplicationUser> userManager,
            IImageService imageService,
            IMapService mapService,
            INotificationService notificationService,
            IRiskPredictionService riskService)
        {
            _context = context;
            _userManager = userManager;
            _imageService = imageService;
            _mapService = mapService;
            _notificationService = notificationService;
            _riskService = riskService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var task = await _context.CleaningTasks
                .Include(t => t.Team).ThenInclude(team => team!.Supervisor)
                .Include(t => t.AssignedBy)
                .Include(t => t.VerifiedBy)
                .Include(t => t.TaskImages.OrderBy(i => i.UploadedAt))
                .Include(t => t.Report).ThenInclude(r => r!.Area)
                .Include(t => t.Report).ThenInclude(r => r!.Drain)
                .Include(t => t.Report).ThenInclude(r => r!.Images)
                .Include(t => t.Report).ThenInclude(r => r!.StatusHistory.OrderByDescending(h => h.ChangedAt))
                .FirstOrDefaultAsync(t => t.TaskId == id);

            if (task == null) return NotFound();

            var vm = new TaskDetailsViewModel
            {
                Task = task,
                GoogleMapsDirectionsUrl = _mapService.BuildGoogleMapsDirectionsUrl(
                    task.Report?.Latitude ?? 23.8103,
                    task.Report?.Longitude ?? 90.4125),
                ProgressForm = new UpdateTaskProgressViewModel
                {
                    TaskId = task.TaskId,
                    NewStatus = task.Status == CleaningTaskStatus.Assigned
                        ? CleaningTaskStatus.InProgress
                        : CleaningTaskStatus.PendingVerification,
                    CompletionNotes = task.CompletionNotes,
                    BlockerIssue = task.BlockerIssue
                },
                VerifyForm = new VerifyTaskViewModel
                {
                    TaskId = task.TaskId,
                    Approve = true
                }
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Cleaner + "," + AppRoles.Admin)]
        public async Task<IActionResult> UpdateProgress(UpdateTaskProgressViewModel model)
        {
            var task = await _context.CleaningTasks
                .Include(t => t.Report)
                .Include(t => t.Team)
                .FirstOrDefaultAsync(t => t.TaskId == model.TaskId);

            if (task == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (model.Photos != null)
            {
                foreach (var photo in model.Photos.Where(p => p != null && p.Length > 0))
                {
                    var saveResult = await _imageService.SaveImageAsync(photo, "tasks");
                    if (!saveResult.Success)
                    {
                        TempData["Error"] = saveResult.ErrorMessage;
                        return RedirectToAction(nameof(Details), new { id = task.TaskId });
                    }

                    _context.TaskImages.Add(new TaskImage
                    {
                        TaskId = task.TaskId,
                        ImagePath = saveResult.RelativePath!,
                        ImageType = model.ImageType,
                        Caption = $"{model.ImageType} photo uploaded by {user.FullName}",
                        UploadedAt = DateTime.UtcNow
                    });
                }
            }

            if (model.NewStatus == CleaningTaskStatus.PendingVerification)
            {
                bool hasAfterPhoto = await _context.TaskImages.AnyAsync(i => i.TaskId == task.TaskId && i.ImageType == TaskImageType.After)
                                     || (model.Photos != null && model.Photos.Any(p => p != null && p.Length > 0) && model.ImageType == TaskImageType.After);
                if (!hasAfterPhoto)
                {
                    TempData["Error"] = "Please upload at least one After-Cleaning photograph before submitting for supervisor verification.";
                    return RedirectToAction(nameof(Details), new { id = task.TaskId });
                }
                task.CompletedAt = DateTime.UtcNow;
            }

            var prevReportStatus = task.Report?.Status ?? ReportStatus.Assigned;
            task.Status = model.NewStatus;
            if (!string.IsNullOrWhiteSpace(model.CompletionNotes))
                task.CompletionNotes = model.CompletionNotes.Trim();
            if (!string.IsNullOrWhiteSpace(model.BlockerIssue))
                task.BlockerIssue = model.BlockerIssue.Trim();

            if (task.Team != null)
            {
                task.Team.AvailabilityStatus = model.NewStatus == CleaningTaskStatus.InProgress
                    ? CrewAvailabilityStatus.Deployed
                    : CrewAvailabilityStatus.Available;
            }

            if (task.Report != null)
            {
                task.Report.Status = model.NewStatus switch
                {
                    CleaningTaskStatus.InProgress => ReportStatus.InProgress,
                    CleaningTaskStatus.PendingVerification => ReportStatus.PendingVerification,
                    CleaningTaskStatus.Blocked or CleaningTaskStatus.Escalated => ReportStatus.Escalated,
                    _ => task.Report.Status
                };

                _context.ReportStatusHistories.Add(new ReportStatusHistory
                {
                    ReportId = task.Report.ReportId,
                    PreviousStatus = prevReportStatus,
                    NewStatus = task.Report.Status,
                    ChangedById = user.Id,
                    ChangedAt = DateTime.UtcNow,
                    Notes = $"Field update ({model.NewStatus}): {model.CompletionNotes ?? model.BlockerIssue ?? "Status updated."}"
                });
            }

            await _context.SaveChangesAsync();

            if (task.Report != null)
            {
                await _notificationService.NotifyUserAsync(
                    task.Report.UserId,
                    $"Update on your report #{task.Report.ReportId}: Cleaning task status is now {task.Status}.",
                    task.Report.ReportId,
                    task.TaskId,
                    "Cleaning Task Update",
                    AlertLevel.Info,
                    AlertType.StatusUpdate,
                    task.Report.AreaId);
            }

            if (!string.IsNullOrWhiteSpace(task.Team?.SupervisorId))
            {
                await _notificationService.NotifyUserAsync(
                    task.Team.SupervisorId,
                    $"Task #{task.TaskId} updated to {task.Status} by {user.FullName}.",
                    task.ReportId,
                    task.TaskId,
                    "Field Submission Update",
                    task.Status == CleaningTaskStatus.Blocked ? AlertLevel.Critical : AlertLevel.Warning,
                    AlertType.StatusUpdate,
                    task.Report?.AreaId);
            }

            TempData["Success"] = $"Task #{task.TaskId} updated to {task.Status}.";
            return RedirectToAction(nameof(Details), new { id = task.TaskId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Supervisor + "," + AppRoles.Admin)]
        public async Task<IActionResult> VerifyCompletion(VerifyTaskViewModel model)
        {
            var task = await _context.CleaningTasks
                .Include(t => t.Report)
                .Include(t => t.Team)
                .FirstOrDefaultAsync(t => t.TaskId == model.TaskId);

            if (task == null) return NotFound();

            var reviewer = await _userManager.GetUserAsync(User);
            if (reviewer == null) return Challenge();

            var prevReportStatus = task.Report?.Status ?? ReportStatus.PendingVerification;
            task.VerifiedById = reviewer.Id;
            task.VerifiedAt = DateTime.UtcNow;
            task.VerificationNotes = model.VerificationNotes?.Trim();

            if (model.Escalate)
            {
                task.Status = CleaningTaskStatus.Escalated;
                if (task.Report != null) task.Report.Status = ReportStatus.Escalated;
            }
            else if (model.Approve)
            {
                task.Status = CleaningTaskStatus.Completed;
                task.CompletedAt ??= DateTime.UtcNow;
                if (task.Report != null) task.Report.Status = ReportStatus.Completed;
                if (task.Team != null) task.Team.AvailabilityStatus = CrewAvailabilityStatus.Available;

                if (task.Report?.DrainId.HasValue == true)
                {
                    await _riskService.RefreshDrainHealthAfterCleaningAsync(task.Report.DrainId.Value);
                }
            }
            else
            {
                task.Status = CleaningTaskStatus.Rejected;
                if (task.Report != null) task.Report.Status = ReportStatus.InProgress;
            }

            if (task.Report != null)
            {
                _context.ReportStatusHistories.Add(new ReportStatusHistory
                {
                    ReportId = task.Report.ReportId,
                    PreviousStatus = prevReportStatus,
                    NewStatus = task.Report.Status,
                    ChangedById = reviewer.Id,
                    ChangedAt = DateTime.UtcNow,
                    Notes = model.VerificationNotes ?? $"Task #{task.TaskId} reviewed as {task.Status}."
                });

                await _notificationService.NotifyUserAsync(
                    task.Report.UserId,
                    task.Status == CleaningTaskStatus.Completed
                        ? $"Good news! Your waterlogging report #{task.Report.ReportId} has been cleaned and verified as Completed."
                        : $"Your report #{task.Report.ReportId} cleaning task was marked {task.Status} for follow-up.",
                    task.Report.ReportId,
                    task.TaskId,
                    task.Status == CleaningTaskStatus.Completed ? "Cleaning Verified" : "Task Follow-Up Needed",
                    task.Status == CleaningTaskStatus.Completed ? AlertLevel.Info : AlertLevel.Warning,
                    AlertType.StatusUpdate,
                    task.Report.AreaId);
            }

            await _context.SaveChangesAsync();
            await _riskService.RecalculateAllAreaRisksAsync($"Task #{task.TaskId} Verified ({task.Status})");

            TempData["Success"] = $"Task #{task.TaskId} reviewed as {task.Status}. Drain health & dynamic risk updated.";
            return RedirectToAction(nameof(Details), new { id = task.TaskId });
        }
    }
}
