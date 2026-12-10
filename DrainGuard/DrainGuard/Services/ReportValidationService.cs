using DrainGuard.Data;
using DrainGuard.Models;
using Microsoft.EntityFrameworkCore;

namespace DrainGuard.Services
{
    public record ReportValidationResult(
        bool IsValid,
        List<string> Errors,
        int? PossibleDuplicateReportId,
        int NearbyVerifiedCount,
        int? NearestDrainId,
        int HistoricIncidentsNearby);

    public record NearbyHistoryCheckDto(
        int ActiveDuplicatesCount,
        int HistoricIncidentsCount,
        int? NearestDuplicateReportId,
        string? NearestDrainCode,
        double? NearestDrainHealthScore);

    public interface IReportValidationService
    {
        Task<ReportValidationResult> ValidateNewReportAsync(
            double latitude,
            double longitude,
            int areaId,
            string description,
            bool locationConsentGiven);

        Task<NearbyHistoryCheckDto> CheckNearbyDuplicatesAndHistoryAsync(double latitude, double longitude, int? areaId = null);
    }

    public class ReportValidationService : IReportValidationService
    {
        private readonly DrainGuardDbContext _context;
        private readonly IMapService _mapService;

        public ReportValidationService(DrainGuardDbContext context, IMapService mapService)
        {
            _context = context;
            _mapService = mapService;
        }

        public async Task<ReportValidationResult> ValidateNewReportAsync(
            double latitude,
            double longitude,
            int areaId,
            string description,
            bool locationConsentGiven)
        {
            var errors = new List<string>();

            if (!locationConsentGiven)
            {
                errors.Add("Please confirm location and photograph consent before submitting a report.");
            }

            if (string.IsNullOrWhiteSpace(description) || description.Trim().Length < 10)
            {
                errors.Add("Please enter a clear description of at least 10 characters.");
            }

            if (!_mapService.IsWithinDhakaBounds(latitude, longitude))
            {
                errors.Add("Selected coordinates appear outside the Dhaka pilot service area (Lat 23.60-23.98, Lng 90.28-90.56).");
            }

            bool areaExists = await _context.Areas.AnyAsync(a => a.AreaId == areaId && a.IsActive);
            if (!areaExists)
            {
                errors.Add("Please select an active Dhaka pilot area.");
            }

            var recentCutoff = DateTime.UtcNow.AddHours(-48);
            var allAreaOrNearby = await _context.WaterloggingReports
                .Select(r => new { r.ReportId, r.Latitude, r.Longitude, r.IsVerified, r.DuplicateGroupId, r.Status, r.CreatedAt })
                .ToListAsync();

            int? possibleDuplicateId = null;
            int nearbyVerifiedCount = 0;
            int historicNearby = 0;
            double closestDist = double.MaxValue;

            foreach (var candidate in allAreaOrNearby)
            {
                double dist = _mapService.CalculateDistanceMeters(latitude, longitude, candidate.Latitude, candidate.Longitude);
                if (dist <= 200)
                {
                    historicNearby++;
                    if (candidate.CreatedAt >= recentCutoff &&
                        candidate.Status != ReportStatus.Completed &&
                        candidate.Status != ReportStatus.Rejected)
                    {
                        if (candidate.IsVerified)
                            nearbyVerifiedCount++;

                        if (dist < closestDist)
                        {
                            closestDist = dist;
                            possibleDuplicateId = candidate.DuplicateGroupId ?? candidate.ReportId;
                        }
                    }
                }
            }

            var drainsInArea = await _context.Drains
                .Where(d => d.AreaId == areaId)
                .Select(d => new { d.DrainId, d.Latitude, d.Longitude })
                .ToListAsync();

            int? nearestDrainId = null;
            double nearestDrainDist = 150;
            foreach (var drain in drainsInArea)
            {
                double dDist = _mapService.CalculateDistanceMeters(latitude, longitude, drain.Latitude, drain.Longitude);
                if (dDist <= nearestDrainDist)
                {
                    nearestDrainDist = dDist;
                    nearestDrainId = drain.DrainId;
                }
            }

            return new ReportValidationResult(
                errors.Count == 0,
                errors,
                possibleDuplicateId,
                nearbyVerifiedCount,
                nearestDrainId,
                historicNearby);
        }

        public async Task<NearbyHistoryCheckDto> CheckNearbyDuplicatesAndHistoryAsync(double latitude, double longitude, int? areaId = null)
        {
            var recentCutoff = DateTime.UtcNow.AddHours(-48);
            var reports = await _context.WaterloggingReports
                .Select(r => new { r.ReportId, r.Latitude, r.Longitude, r.Status, r.CreatedAt, r.DuplicateGroupId })
                .ToListAsync();

            int activeDups = 0;
            int historicCount = 0;
            int? nearestDupId = null;
            double minDist = double.MaxValue;

            foreach (var r in reports)
            {
                double dist = _mapService.CalculateDistanceMeters(latitude, longitude, r.Latitude, r.Longitude);
                if (dist <= 200)
                {
                    historicCount++;
                    if (r.CreatedAt >= recentCutoff && r.Status != ReportStatus.Completed && r.Status != ReportStatus.Rejected)
                    {
                        activeDups++;
                        if (dist < minDist)
                        {
                            minDist = dist;
                            nearestDupId = r.DuplicateGroupId ?? r.ReportId;
                        }
                    }
                }
            }

            var drainsQuery = _context.Drains.AsQueryable();
            if (areaId.HasValue) drainsQuery = drainsQuery.Where(d => d.AreaId == areaId.Value);

            var drains = await drainsQuery.ToListAsync();
            Drain? nearestDrain = null;
            double nearestDrainDist = 250;
            foreach (var d in drains)
            {
                double dist = _mapService.CalculateDistanceMeters(latitude, longitude, d.Latitude, d.Longitude);
                if (dist <= nearestDrainDist)
                {
                    nearestDrainDist = dist;
                    nearestDrain = d;
                }
            }

            return new NearbyHistoryCheckDto(
                activeDups,
                historicCount,
                nearestDupId,
                nearestDrain?.ReferenceCode,
                nearestDrain?.HealthScore);
        }
    }
}
