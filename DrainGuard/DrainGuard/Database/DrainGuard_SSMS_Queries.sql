-- ============================================================================
-- DrainGuard BD - SQL Server Management Studio (SSMS) Operations & Analytics Queries
-- Target Database: DrainGuardDb
-- ============================================================================

USE [DrainGuardDb];
GO

-- 0. OPTIONAL DEV RESET (Run ONLY if upgrading an older DrainGuardDb created before the 12-feature expansion)
/*
USE master;
ALTER DATABASE [DrainGuardDb] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE [DrainGuardDb];
-- Then run the DrainGuard app once; DbInitializer will recreate & seed DrainGuardDb automatically.
*/

-- 1. Real-Time Rainfall & Weather Monitoring
SELECT TOP 10
    w.ObservationId,
    ISNULL(a.AreaName, 'Dhaka-Wide') AS ScopeArea,
    w.Source,
    w.RainfallMmPerHour,
    w.ForecastNext3HoursMm,
    w.WeatherCondition,
    w.IsHeavyRainAlert,
    w.ObservedAt
FROM dbo.WeatherObservations w
LEFT JOIN dbo.Areas a ON w.AreaId = a.AreaId
ORDER BY w.ObservedAt DESC;

-- 2. Latest AI Waterlogging Risk Predictions by Dhaka Pilot Area
WITH LatestPred AS (
    SELECT *,
           ROW_NUMBER() OVER (PARTITION BY AreaId ORDER BY PredictedAt DESC) AS rn
    FROM dbo.WaterloggingRiskPredictions
)
SELECT
    a.AreaName,
    a.WardNumber,
    p.RiskScore,
    CASE p.RiskLevel
        WHEN 4 THEN 'Critical'
        WHEN 3 THEN 'High'
        WHEN 2 THEN 'Medium'
        ELSE 'Low'
    END AS RiskCategory,
    p.RainfallContribution,
    p.DrainHealthContribution,
    p.HistoricalDensityContribution,
    p.ActiveIncidentsContribution,
    p.Explanation,
    p.PredictedAt
FROM LatestPred p
INNER JOIN dbo.Areas a ON p.AreaId = a.AreaId
WHERE p.rn = 1
ORDER BY p.RiskScore DESC;

-- 3. Dynamic Risk Update Audit Trail
SELECT TOP 20
    l.LogId,
    a.AreaName,
    l.PreviousRiskScore,
    l.NewRiskScore,
    CAST(ROUND(l.NewRiskScore - l.PreviousRiskScore, 1) AS DECIMAL(5,1)) AS Delta,
    l.TriggerEvent,
    l.UpdatedAt
FROM dbo.RiskUpdateLogs l
INNER JOIN dbo.Areas a ON l.AreaId = a.AreaId
ORDER BY l.UpdatedAt DESC;

-- 4. AI Cleanup Priority & Drain Health Score Ranking
SELECT
    d.ReferenceCode,
    d.DrainName,
    a.AreaName,
    d.HealthScore,
    d.BlockageRiskFactor,
    CASE d.Condition
        WHEN 1 THEN 'Good'
        WHEN 2 THEN 'Partially Blocked'
        WHEN 3 THEN 'Severely Blocked'
        ELSE 'Damaged'
    END AS DrainCondition,
    COUNT(r.ReportId) AS LinkedReports,
    d.LastCleanedAt
FROM dbo.Drains d
INNER JOIN dbo.Areas a ON d.AreaId = a.AreaId
LEFT JOIN dbo.WaterloggingReports r ON r.DrainId = d.DrainId
GROUP BY d.ReferenceCode, d.DrainName, a.AreaName, d.HealthScore, d.BlockageRiskFactor, d.Condition, d.LastCleanedAt
ORDER BY d.HealthScore ASC;

-- 5. Citizen Reports, Duplicate Clusters & AI Image Screening Summary
SELECT
    r.ReportId,
    a.AreaName,
    r.Address,
    r.PriorityScore,
    r.DuplicateGroupId,
    r.IsVerified,
    CASE r.Status
        WHEN 1 THEN 'Submitted'
        WHEN 2 THEN 'Verified'
        WHEN 3 THEN 'Assigned'
        WHEN 4 THEN 'InProgress'
        WHEN 5 THEN 'PendingVerification'
        WHEN 6 THEN 'Completed'
        WHEN 7 THEN 'Rejected'
        ELSE 'Escalated'
    END AS LifecycleStatus,
    ia.WaterloggingConfidence,
    ia.DebrisIndicators,
    ia.NeedsHumanReview
FROM dbo.WaterloggingReports r
INNER JOIN dbo.Areas a ON r.AreaId = a.AreaId
LEFT JOIN dbo.ReportImages ri ON ri.ReportId = r.ReportId
LEFT JOIN dbo.ImageAnalysisResults ia ON ia.ReportImageId = ri.ImageId
ORDER BY r.PriorityScore DESC, r.CreatedAt DESC;

-- 6. Crew Management, Incident Timeline & Before/After Verification Check
SELECT
    t.TaskId,
    ct.TeamName,
    ct.VehicleCode,
    CASE ct.AvailabilityStatus
        WHEN 1 THEN 'Available'
        WHEN 2 THEN 'Deployed'
        WHEN 3 THEN 'Standby'
        ELSE 'OffDuty'
    END AS CrewAvailability,
    r.ReportId,
    a.AreaName,
    t.AssignedAt,
    t.CompletedAt,
    t.VerifiedAt,
    SUM(CASE WHEN ti.ImageType = 1 THEN 1 ELSE 0 END) AS BeforePhotoCount,
    SUM(CASE WHEN ti.ImageType = 2 THEN 1 ELSE 0 END) AS AfterPhotoCount
FROM dbo.CleaningTasks t
INNER JOIN dbo.CleaningTeams ct ON t.TeamId = ct.TeamId
INNER JOIN dbo.WaterloggingReports r ON t.ReportId = r.ReportId
INNER JOIN dbo.Areas a ON r.AreaId = a.AreaId
LEFT JOIN dbo.TaskImages ti ON ti.TaskId = t.TaskId
GROUP BY t.TaskId, ct.TeamName, ct.VehicleCode, ct.AvailabilityStatus, r.ReportId, a.AreaName, t.AssignedAt, t.CompletedAt, t.VerifiedAt
ORDER BY t.AssignedAt DESC;

-- 7. User Alerts & Policy Summary Aggregation
SELECT
    a.AreaName,
    a.CityCorporation,
    a.WardNumber,
    COUNT(DISTINCT r.ReportId) AS TotalReports,
    SUM(CASE WHEN r.Status = 6 THEN 1 ELSE 0 END) AS CompletedReports,
    AVG(d.HealthScore) AS AvgDrainHealth,
    AVG(CAST(DATEDIFF(MINUTE, t.AssignedAt, t.CompletedAt) AS FLOAT) / 60.0) AS AvgResolutionHours
FROM dbo.Areas a
LEFT JOIN dbo.WaterloggingReports r ON r.AreaId = a.AreaId
LEFT JOIN dbo.Drains d ON d.AreaId = a.AreaId
LEFT JOIN dbo.CleaningTasks t ON t.ReportId = r.ReportId AND t.CompletedAt IS NOT NULL
GROUP BY a.AreaName, a.CityCorporation, a.WardNumber
ORDER BY TotalReports DESC;
GO
