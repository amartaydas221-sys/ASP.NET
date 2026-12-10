using DrainGuard.Data;
using DrainGuard.Models;
using DrainGuard.Services;
using DrainGuard.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrainGuard.Controllers
{
    public class MapController : Controller
    {
        private readonly DrainGuardDbContext _context;
        private readonly IMapService _mapService;
        private readonly IRiskPredictionService _riskService;

        public MapController(
            DrainGuardDbContext context,
            IMapService mapService,
            IRiskPredictionService riskService)
        {
            _context = context;
            _mapService = mapService;
            _riskService = riskService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? areaId = null, ReportSeverity? severity = null, ReportStatus? status = null)
        {
            var vm = new MapExplorerViewModel
            {
                Areas = await _context.Areas.Where(a => a.IsActive).OrderBy(a => a.AreaName).ToListAsync(),
                Drains = await _context.Drains.Include(d => d.Area).ToListAsync(),
                SelectedAreaId = areaId,
                SelectedSeverity = severity,
                SelectedStatus = status,
                GoogleMapsApiKey = _mapService.GetGoogleMapsApiKey(),
                CenterLat = _mapService.DefaultCenterLat,
                CenterLng = _mapService.DefaultCenterLng,
                Zoom = _mapService.DefaultZoom
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetMarkers(int? areaId = null, ReportSeverity? severity = null, ReportStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.WaterloggingReports
                .Include(r => r.Area)
                .AsQueryable();

            if (areaId.HasValue)
                query = query.Where(r => r.AreaId == areaId.Value);

            if (severity.HasValue)
                query = query.Where(r => r.Severity == severity.Value);

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            if (fromDate.HasValue)
                query = query.Where(r => r.CreatedAt >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(r => r.CreatedAt <= toDate.Value.Date.AddDays(1));

            var markers = await query
                .OrderByDescending(r => r.PriorityScore)
                .Select(r => new MapMarkerDto
                {
                    ReportId = r.ReportId,
                    Latitude = r.Latitude,
                    Longitude = r.Longitude,
                    AreaName = r.Area != null ? r.Area.AreaName : "Dhaka",
                    Address = r.Address,
                    Description = r.Description.Length > 140 ? r.Description.Substring(0, 140) + "..." : r.Description,
                    Severity = r.Severity.ToString(),
                    Status = r.Status.ToString(),
                    PriorityScore = r.PriorityScore,
                    PriorityCategory = r.PriorityCategory.ToString(),
                    CreatedAt = r.CreatedAt,
                    IsVerified = r.IsVerified,
                    IsSampleData = r.IsSampleData,
                    DetailsUrl = $"/Report/Details/{r.ReportId}"
                })
                .ToListAsync();

            return Json(markers);
        }

        [HttpGet]
        public async Task<IActionResult> GetRiskLayer()
        {
            var predictions = await _riskService.GetLatestAreaPredictionsAsync();
            var drains = await _context.Drains.Include(d => d.Area).ToListAsync();

            var riskZones = predictions.Select(p => new
            {
                areaId = p.AreaId,
                areaName = p.Area?.AreaName ?? "Dhaka",
                wardNumber = p.Area?.WardNumber ?? "",
                latitude = p.Area?.CenterLatitude ?? 23.8103,
                longitude = p.Area?.CenterLongitude ?? 90.4125,
                riskScore = p.RiskScore,
                riskLevel = p.RiskLevel.ToString(),
                explanation = p.Explanation,
                predictedAt = p.PredictedAt
            });

            var drainMarkers = drains.Select(d => new
            {
                drainId = d.DrainId,
                referenceCode = d.ReferenceCode,
                drainName = d.DrainName,
                areaName = d.Area?.AreaName ?? "Dhaka",
                latitude = d.Latitude,
                longitude = d.Longitude,
                healthScore = d.HealthScore,
                condition = d.Condition.ToString()
            });

            return Json(new { riskZones, drainMarkers });
        }
    }
}
