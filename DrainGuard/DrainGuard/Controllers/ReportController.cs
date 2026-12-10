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
    [Authorize]
    public class ReportController : Controller
    {
        private readonly DrainGuardDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPriorityService _priorityService;
        private readonly IImageService _imageService;
        private readonly IImageAnalysisService _imageAnalysisService;
        private readonly IReportValidationService _validationService;
        private readonly IMapService _mapService;
        private readonly INotificationService _notificationService;
        private readonly IRiskPredictionService _riskService;
        private readonly IConfiguration _configuration;

        public ReportController(
            DrainGuardDbContext context,
            UserManager<ApplicationUser> userManager,
            IPriorityService priorityService,
            IImageService imageService,
            IImageAnalysisService imageAnalysisService,
            IReportValidationService validationService,
            IMapService mapService,
            INotificationService notificationService,
            IRiskPredictionService riskService,
            IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _priorityService = priorityService;
            _imageService = imageService;
            _imageAnalysisService = imageAnalysisService;
            _validationService = validationService;
            _mapService = mapService;
            _notificationService = notificationService;
            _riskService = riskService;
            _configuration = configuration;
        }

        [Authorize(Roles = AppRoles.Citizen)]
        public async Task<IActionResult> Dashboard(double? lat = null, double? lng = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var myReports = await _context.WaterloggingReports
                .Include(r => r.Area)
                .Include(r => r.Images)
                .Include(r => r.CleaningTasks).ThenInclude(t => t.Team)
                .Where(r => r.UserId == user.Id)
                .OrderByDescending(r => r.CreatedAt)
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
                    Latitude = r.Latitude,
                    Longitude = r.Longitude,
                    CreatedAt = r.CreatedAt,
                    IsSampleData = r.IsSampleData,
                    ThumbnailPath = r.Images.OrderBy(i => i.UploadedAt).Select(i => i.ImagePath).FirstOrDefault(),
                    AssignedTeamName = r.CleaningTasks.OrderByDescending(t => t.AssignedAt).Select(t => t.Team != null ? t.Team.TeamName : null).FirstOrDefault()
                })
                .ToListAsync();

            double refLat = lat ?? _mapService.DefaultCenterLat;
            double refLng = lng ?? _mapService.DefaultCenterLng;

            var activeCandidates = await _context.WaterloggingReports
                .Include(r => r.Area)
                .Where(r => r.Status != ReportStatus.Rejected && r.Status != ReportStatus.Completed)
                .OrderByDescending(r => r.PriorityScore)
                .Take(40)
                .ToListAsync();

            var nearby = activeCandidates
                .Select(r => new NearbyReportViewModel
                {
                    ReportId = r.ReportId,
                    AreaName = r.Area?.AreaName ?? "Dhaka",
                    Address = r.Address,
                    Description = r.Description,
                    Severity = r.Severity,
                    Status = r.Status,
                    PriorityScore = r.PriorityScore,
                    DistanceMeters = Math.Round(_mapService.CalculateDistanceMeters(refLat, refLng, r.Latitude, r.Longitude)),
                    CreatedAt = r.CreatedAt,
                    IsSampleData = r.IsSampleData
                })
                .OrderBy(r => r.DistanceMeters)
                .Take(6)
                .ToList();

            var notifications = await _context.Notifications
                .Where(n => n.UserId == user.Id)
                .OrderByDescending(n => n.CreatedAt)
                .Take(12)
                .ToListAsync();

            var vm = new CitizenDashboardViewModel
            {
                CitizenName = user.FullName,
                MyTotalReports = myReports.Count,
                MyActiveReports = myReports.Count(r => r.Status != ReportStatus.Completed && r.Status != ReportStatus.Rejected),
                MyCompletedReports = myReports.Count(r => r.Status == ReportStatus.Completed),
                UnreadNotifications = notifications.Count(n => !n.IsRead),
                MyReports = myReports,
                NearbyReports = nearby,
                Notifications = notifications
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Alerts()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var alerts = await _context.Notifications
                .Where(n => n.UserId == user.Id)
                .OrderByDescending(n => n.CreatedAt)
                .Take(30)
                .ToListAsync();

            return View(alerts);
        }

        [HttpGet]
        public async Task<IActionResult> CheckNearbyDuplicates(double lat, double lng, int? areaId = null)
        {
            var result = await _validationService.CheckNearbyDuplicatesAndHistoryAsync(lat, lng, areaId);
            return Json(result);
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Citizen + "," + AppRoles.Admin)]
        public async Task<IActionResult> Create()
        {
            var areas = await _context.Areas.Where(a => a.IsActive).OrderBy(a => a.AreaName).ToListAsync();
            var vm = new CreateReportViewModel
            {
                AreaId = areas.FirstOrDefault()?.AreaId ?? 0,
                Latitude = areas.FirstOrDefault()?.CenterLatitude ?? _mapService.DefaultCenterLat,
                Longitude = areas.FirstOrDefault()?.CenterLongitude ?? _mapService.DefaultCenterLng,
                AvailableAreas = areas
            };
            ViewBag.GoogleMapsApiKey = _mapService.GetGoogleMapsApiKey();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Citizen + "," + AppRoles.Admin)]
        public async Task<IActionResult> Create(CreateReportViewModel model)
        {
            model.AvailableAreas = await _context.Areas.Where(a => a.IsActive).OrderBy(a => a.AreaName).ToListAsync();
            ViewBag.GoogleMapsApiKey = _mapService.GetGoogleMapsApiKey();

            var validation = await _validationService.ValidateNewReportAsync(
                model.Latitude,
                model.Longitude,
                model.AreaId,
                model.Description,
                model.LocationConsentGiven);

            foreach (var err in validation.Errors)
            {
                ModelState.AddModelError(string.Empty, err);
            }

            int maxImages = _configuration.GetValue<int?>("UploadSettings:MaxReportImages") ?? 5;
            if (model.Photos != null && model.Photos.Count > maxImages)
            {
                ModelState.AddModelError(nameof(model.Photos), $"You can upload at most {maxImages} photographs per report.");
            }

            if (model.Photos != null)
            {
                foreach (var photo in model.Photos)
                {
                    if (photo != null && photo.Length > 0 && !_imageService.IsValidImageFile(photo, out var imgErr))
                    {
                        ModelState.AddModelError(nameof(model.Photos), imgErr);
                    }
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var area = await _context.Areas.FindAsync(model.AreaId);
            double locationImportance = model.LocationImportanceScore > 0
                ? model.LocationImportanceScore
                : (area?.PublicImportanceBaseline ?? 60);

            double? drainHealth = null;
            if (validation.NearestDrainId.HasValue)
            {
                var drain = await _context.Drains.FindAsync(validation.NearestDrainId.Value);
                drainHealth = drain?.HealthScore;
            }

            var report = new WaterloggingReport
            {
                UserId = user.Id,
                AreaId = model.AreaId,
                DrainId = validation.NearestDrainId,
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                Address = model.Address?.Trim(),
                Description = model.Description.Trim(),
                EstimatedWaterDepth = model.EstimatedWaterDepth,
                EstimatedDepthInches = model.EstimatedDepthInches,
                RoadAccessibility = model.RoadAccessibility,
                LocationImportanceScore = locationImportance,
                DuplicateGroupId = validation.PossibleDuplicateReportId,
                LocationConsentGiven = model.LocationConsentGiven,
                Status = ReportStatus.Submitted,
                IsVerified = false,
                CreatedAt = DateTime.UtcNow,
                IsSampleData = false
            };

            var breakdown = _priorityService.CalculatePriority(report, validation.NearbyVerifiedCount, locationImportance, drainHealth);
            report.PriorityScore = breakdown.TotalScore;
            report.PriorityCategory = breakdown.Category;
            report.Severity = breakdown.SuggestedSeverity;

            _context.WaterloggingReports.Add(report);
            await _context.SaveChangesAsync();

            var savedImages = new List<ReportImage>();
            if (model.Photos != null)
            {
                foreach (var photo in model.Photos.Where(p => p != null && p.Length > 0))
                {
                    var saveResult = await _imageService.SaveImageAsync(photo, "reports");
                    if (saveResult.Success && saveResult.RelativePath != null)
                    {
                        var imgEntity = new ReportImage
                        {
                            ReportId = report.ReportId,
                            ImagePath = saveResult.RelativePath,
                            OriginalFileName = Path.GetFileName(photo.FileName),
                            UploadedAt = DateTime.UtcNow
                        };
                        _context.ReportImages.Add(imgEntity);
                        savedImages.Add(imgEntity);
                    }
                }
                await _context.SaveChangesAsync();

                foreach (var savedImg in savedImages)
                {
                    await _imageAnalysisService.AnalyzeReportImageAsync(savedImg.ImageId, savedImg.ImagePath, report.Description);
                }
            }

            _context.ReportStatusHistories.Add(new ReportStatusHistory
            {
                ReportId = report.ReportId,
                PreviousStatus = ReportStatus.Submitted,
                NewStatus = ReportStatus.Submitted,
                ChangedById = user.Id,
                ChangedAt = DateTime.UtcNow,
                Notes = validation.PossibleDuplicateReportId.HasValue
                    ? $"Report submitted (linked to nearby incident #{validation.PossibleDuplicateReportId}; {validation.HistoricIncidentsNearby} historical incident(s) within 200m)."
                    : $"Report submitted by citizen ({validation.HistoricIncidentsNearby} historical incident(s) within 200m)."
            });

            _context.PriorityScoreAudits.Add(new PriorityScoreAudit
            {
                ReportId = report.ReportId,
                WaterDepthScore = breakdown.WaterDepthScore,
                RoadAccessibilityScore = breakdown.RoadAccessibilityScore,
                VerifiedReportScore = breakdown.VerifiedReportScore,
                DurationScore = breakdown.DurationScore,
                LocationImportanceScore = breakdown.LocationImportanceScore,
                TotalScore = breakdown.TotalScore,
                DuplicateCount = breakdown.VerifiedDuplicateCount,
                CalculatedAt = DateTime.UtcNow,
                Reason = $"Initial calculation (Drain health bonus: +{breakdown.DrainHealthBonus})"
            });

            await _context.SaveChangesAsync();

            await _riskService.RecalculateAllAreaRisksAsync($"New Citizen Report #{report.ReportId} ({area?.AreaName})");

            await _notificationService.NotifyUserAsync(
                user.Id,
                $"Report #{report.ReportId} submitted in {area?.AreaName ?? "Dhaka"} with priority {report.PriorityScore}/100 ({report.PriorityCategory}).",
                report.ReportId,
                null,
                "Report Received",
                report.Severity == ReportSeverity.Critical ? AlertLevel.Warning : AlertLevel.Info,
                AlertType.StatusUpdate,
                report.AreaId);

            TempData["Success"] = validation.PossibleDuplicateReportId.HasValue
                ? $"Report #{report.ReportId} submitted & grouped near incident #{validation.PossibleDuplicateReportId}. AI Image screening & Dynamic Risk Update completed."
                : $"Report #{report.ReportId} submitted! Priority Score: {report.PriorityScore}/100 ({report.PriorityCategory}).";

            return RedirectToAction(nameof(Details), new { id = report.ReportId });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var report = await _context.WaterloggingReports
                .Include(r => r.Area)
                .Include(r => r.Drain)
                .Include(r => r.User)
                .Include(r => r.Images).ThenInclude(i => i.AnalysisResult)
                .Include(r => r.StatusHistory.OrderByDescending(h => h.ChangedAt)).ThenInclude(h => h.ChangedBy)
                .Include(r => r.CleaningTasks).ThenInclude(t => t.Team)
                .Include(r => r.CleaningTasks).ThenInclude(t => t.TaskImages)
                .FirstOrDefaultAsync(r => r.ReportId == id);

            if (report == null) return NotFound();

            var latestAudit = await _context.PriorityScoreAudits
                .Where(a => a.ReportId == id)
                .OrderByDescending(a => a.CalculatedAt)
                .FirstOrDefaultAsync();

            int groupKey = report.DuplicateGroupId ?? report.ReportId;
            var possibleDuplicates = await _context.WaterloggingReports
                .Include(r => r.Area)
                .Where(r => r.ReportId != report.ReportId &&
                            (r.DuplicateGroupId == groupKey || r.ReportId == groupKey))
                .OrderByDescending(r => r.CreatedAt)
                .Take(6)
                .ToListAsync();

            var vm = new ReportDetailsViewModel
            {
                Report = report,
                LatestTask = report.CleaningTasks.OrderByDescending(t => t.AssignedAt).FirstOrDefault(),
                LatestPriorityAudit = latestAudit,
                PossibleDuplicates = possibleDuplicates,
                GoogleMapsDirectionsUrl = _mapService.BuildGoogleMapsDirectionsUrl(report.Latitude, report.Longitude)
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkNotificationRead(int notificationId, string? returnAction = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.NotificationId == notificationId && n.UserId == user.Id);

            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }

            if (string.Equals(returnAction, "Alerts", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction(nameof(Alerts));

            return User.IsInRole(AppRoles.Citizen)
                ? RedirectToAction(nameof(Dashboard))
                : RedirectToAction(nameof(Alerts));
        }
    }
}
