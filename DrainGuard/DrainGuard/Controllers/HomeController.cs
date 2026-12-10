using System.Diagnostics;
using DrainGuard.Data;
using DrainGuard.Models;
using DrainGuard.Services;
using DrainGuard.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrainGuard.Controllers
{
    public class HomeController : Controller
    {
        private readonly DrainGuardDbContext _context;

        public HomeController(DrainGuardDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var reportsQuery = _context.WaterloggingReports
                .Include(r => r.Area)
                .Include(r => r.User)
                .Include(r => r.Images);

            var recentReports = await reportsQuery
                .OrderByDescending(r => r.CreatedAt)
                .Take(6)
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
                    ReporterName = "Citizen Reporter"
                })
                .ToListAsync();

            var vm = new HomeLandingViewModel
            {
                TotalReports = await _context.WaterloggingReports.CountAsync(),
                ActiveCriticalReports = await _context.WaterloggingReports.CountAsync(r =>
                    (r.Severity == ReportSeverity.Critical || r.Severity == ReportSeverity.High) &&
                    r.Status != ReportStatus.Completed &&
                    r.Status != ReportStatus.Rejected),
                CompletedTasks = await _context.CleaningTasks.CountAsync(t => t.Status == CleaningTaskStatus.Completed),
                ActivePilotAreas = await _context.Areas.CountAsync(a => a.IsActive),
                HasSampleData = await _context.WaterloggingReports.AnyAsync(r => r.IsSampleData),
                PilotAreas = await _context.Areas.Where(a => a.IsActive).OrderBy(a => a.AreaName).ToListAsync(),
                RecentReports = recentReports
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetLanguage(string lang, string? returnUrl = null)
        {
            var normalized = string.Equals(lang, "bn", StringComparison.OrdinalIgnoreCase) ? "bn" : "en";
            Response.Cookies.Append(LanguageHelper.CookieName, normalized, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = false,
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            });

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
