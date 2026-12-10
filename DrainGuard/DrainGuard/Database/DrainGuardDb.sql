-- DrainGuard BD - SQL Server Reference Schema Script
-- Database Name: DrainGuardDb
-- Note: EF Core Code-First automatically creates and seeds DrainGuardDb on startup
-- via DbInitializer.InitializeAsync(). If you already ran an earlier version of
-- DrainGuardDb, drop the old dev DB or run the ALTER statements in
-- Database/DrainGuard_SSMS_Queries.sql.

IF DB_ID('DrainGuardDb') IS NULL
BEGIN
    CREATE DATABASE [DrainGuardDb];
END
GO

USE [DrainGuardDb];
GO

IF OBJECT_ID('dbo.Areas', 'U') IS NULL
CREATE TABLE dbo.Areas (
    AreaId INT IDENTITY(1,1) PRIMARY KEY,
    AreaName NVARCHAR(100) NOT NULL,
    ZoneName NVARCHAR(100) NOT NULL,
    CityCorporation NVARCHAR(100) NOT NULL,
    WardNumber NVARCHAR(30) NOT NULL,
    CenterLatitude FLOAT NOT NULL,
    CenterLongitude FLOAT NOT NULL,
    PublicImportanceBaseline FLOAT NOT NULL DEFAULT 60,
    IsActive BIT NOT NULL DEFAULT 1,
    IsSampleData BIT NOT NULL DEFAULT 0
);

IF OBJECT_ID('dbo.Drains', 'U') IS NULL
CREATE TABLE dbo.Drains (
    DrainId INT IDENTITY(1,1) PRIMARY KEY,
    AreaId INT NOT NULL FOREIGN KEY REFERENCES dbo.Areas(AreaId),
    ReferenceCode NVARCHAR(50) NOT NULL UNIQUE,
    DrainName NVARCHAR(150) NOT NULL,
    Latitude FLOAT NOT NULL,
    Longitude FLOAT NOT NULL,
    DrainType NVARCHAR(60) NOT NULL,
    Condition INT NOT NULL,
    HealthScore FLOAT NOT NULL DEFAULT 70,
    BlockageRiskFactor FLOAT NOT NULL DEFAULT 30,
    LastInspectionDate DATETIME2 NULL,
    LastCleanedAt DATETIME2 NULL,
    IsSampleData BIT NOT NULL DEFAULT 0
);

IF OBJECT_ID('dbo.CleaningTeams', 'U') IS NULL
CREATE TABLE dbo.CleaningTeams (
    TeamId INT IDENTITY(1,1) PRIMARY KEY,
    TeamName NVARCHAR(120) NOT NULL,
    SupervisorId NVARCHAR(450) NULL,
    ContactNumber NVARCHAR(30) NOT NULL,
    AssignedZone NVARCHAR(100) NOT NULL,
    VehicleCode NVARCHAR(40) NULL,
    AvailabilityStatus INT NOT NULL DEFAULT 1,
    CapacityPerShift INT NOT NULL DEFAULT 4,
    IsActive BIT NOT NULL DEFAULT 1,
    IsSampleData BIT NOT NULL DEFAULT 0
);

IF OBJECT_ID('dbo.WaterloggingReports', 'U') IS NULL
CREATE TABLE dbo.WaterloggingReports (
    ReportId INT IDENTITY(1,1) PRIMARY KEY,
    UserId NVARCHAR(450) NOT NULL,
    AreaId INT NOT NULL FOREIGN KEY REFERENCES dbo.Areas(AreaId),
    DrainId INT NULL FOREIGN KEY REFERENCES dbo.Drains(DrainId),
    Latitude FLOAT NOT NULL,
    Longitude FLOAT NOT NULL,
    Address NVARCHAR(250) NULL,
    Description NVARCHAR(1500) NOT NULL,
    EstimatedWaterDepth INT NOT NULL,
    EstimatedDepthInches FLOAT NULL,
    RoadAccessibility INT NOT NULL,
    LocationImportanceScore FLOAT NOT NULL DEFAULT 50,
    Severity INT NOT NULL,
    PriorityScore FLOAT NOT NULL,
    PriorityCategory INT NOT NULL,
    Status INT NOT NULL,
    IsVerified BIT NOT NULL DEFAULT 0,
    DuplicateGroupId INT NULL,
    LocationConsentGiven BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    VerifiedAt DATETIME2 NULL,
    IsSampleData BIT NOT NULL DEFAULT 0
);

IF OBJECT_ID('dbo.ReportImages', 'U') IS NULL
CREATE TABLE dbo.ReportImages (
    ImageId INT IDENTITY(1,1) PRIMARY KEY,
    ReportId INT NOT NULL FOREIGN KEY REFERENCES dbo.WaterloggingReports(ReportId) ON DELETE CASCADE,
    ImagePath NVARCHAR(300) NOT NULL,
    OriginalFileName NVARCHAR(150) NULL,
    UploadedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

IF OBJECT_ID('dbo.ImageAnalysisResults', 'U') IS NULL
CREATE TABLE dbo.ImageAnalysisResults (
    AnalysisId INT IDENTITY(1,1) PRIMARY KEY,
    ReportImageId INT NOT NULL UNIQUE FOREIGN KEY REFERENCES dbo.ReportImages(ImageId) ON DELETE CASCADE,
    WaterloggingDetected BIT NOT NULL,
    WaterloggingConfidence FLOAT NOT NULL,
    EstimatedVisualSeverity INT NOT NULL,
    DebrisDetected BIT NOT NULL,
    DebrisIndicators NVARCHAR(250) NOT NULL,
    NeedsHumanReview BIT NOT NULL,
    AnalysisSummary NVARCHAR(500) NOT NULL,
    AnalyzerEngine NVARCHAR(100) NOT NULL,
    AnalyzedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

IF OBJECT_ID('dbo.CleaningTasks', 'U') IS NULL
CREATE TABLE dbo.CleaningTasks (
    TaskId INT IDENTITY(1,1) PRIMARY KEY,
    ReportId INT NOT NULL FOREIGN KEY REFERENCES dbo.WaterloggingReports(ReportId),
    TeamId INT NOT NULL FOREIGN KEY REFERENCES dbo.CleaningTeams(TeamId),
    AssignedById NVARCHAR(450) NOT NULL,
    PriorityScore FLOAT NOT NULL,
    AssignedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    TargetCompletionAt DATETIME2 NULL,
    CompletedAt DATETIME2 NULL,
    Status INT NOT NULL,
    CompletionNotes NVARCHAR(1500) NULL,
    BlockerIssue NVARCHAR(1000) NULL,
    VerifiedById NVARCHAR(450) NULL,
    VerifiedAt DATETIME2 NULL,
    VerificationNotes NVARCHAR(1000) NULL,
    IsSampleData BIT NOT NULL DEFAULT 0
);

IF OBJECT_ID('dbo.TaskImages', 'U') IS NULL
CREATE TABLE dbo.TaskImages (
    ImageId INT IDENTITY(1,1) PRIMARY KEY,
    TaskId INT NOT NULL FOREIGN KEY REFERENCES dbo.CleaningTasks(TaskId) ON DELETE CASCADE,
    ImagePath NVARCHAR(300) NOT NULL,
    ImageType INT NOT NULL,
    Caption NVARCHAR(200) NULL,
    UploadedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

IF OBJECT_ID('dbo.Notifications', 'U') IS NULL
CREATE TABLE dbo.Notifications (
    NotificationId INT IDENTITY(1,1) PRIMARY KEY,
    UserId NVARCHAR(450) NOT NULL,
    ReportId INT NULL,
    TaskId INT NULL,
    AreaId INT NULL,
    Title NVARCHAR(120) NOT NULL DEFAULT 'DrainGuard Alert',
    AlertLevel INT NOT NULL DEFAULT 1,
    AlertType INT NOT NULL DEFAULT 1,
    Message NVARCHAR(500) NOT NULL,
    IsRead BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

IF OBJECT_ID('dbo.ReportStatusHistories', 'U') IS NULL
CREATE TABLE dbo.ReportStatusHistories (
    HistoryId INT IDENTITY(1,1) PRIMARY KEY,
    ReportId INT NOT NULL FOREIGN KEY REFERENCES dbo.WaterloggingReports(ReportId) ON DELETE CASCADE,
    PreviousStatus INT NOT NULL,
    NewStatus INT NOT NULL,
    ChangedById NVARCHAR(450) NULL,
    ChangedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Notes NVARCHAR(500) NULL
);

IF OBJECT_ID('dbo.PriorityScoreAudits', 'U') IS NULL
CREATE TABLE dbo.PriorityScoreAudits (
    AuditId INT IDENTITY(1,1) PRIMARY KEY,
    ReportId INT NOT NULL FOREIGN KEY REFERENCES dbo.WaterloggingReports(ReportId) ON DELETE CASCADE,
    WaterDepthScore FLOAT NOT NULL,
    RoadAccessibilityScore FLOAT NOT NULL,
    VerifiedReportScore FLOAT NOT NULL,
    DurationScore FLOAT NOT NULL,
    LocationImportanceScore FLOAT NOT NULL,
    TotalScore FLOAT NOT NULL,
    DuplicateCount INT NOT NULL,
    CalculatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Reason NVARCHAR(300) NOT NULL
);

IF OBJECT_ID('dbo.WeatherObservations', 'U') IS NULL
CREATE TABLE dbo.WeatherObservations (
    ObservationId INT IDENTITY(1,1) PRIMARY KEY,
    AreaId INT NULL FOREIGN KEY REFERENCES dbo.Areas(AreaId),
    Source NVARCHAR(80) NOT NULL,
    RainfallMmPerHour FLOAT NOT NULL,
    ForecastNext3HoursMm FLOAT NOT NULL,
    TemperatureCelsius FLOAT NOT NULL,
    HumidityPercent FLOAT NOT NULL,
    WindSpeedKmh FLOAT NOT NULL,
    WeatherCondition NVARCHAR(100) NOT NULL,
    IsHeavyRainAlert BIT NOT NULL,
    ObservedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    IsSampleData BIT NOT NULL DEFAULT 0
);

IF OBJECT_ID('dbo.WaterloggingRiskPredictions', 'U') IS NULL
CREATE TABLE dbo.WaterloggingRiskPredictions (
    PredictionId INT IDENTITY(1,1) PRIMARY KEY,
    AreaId INT NOT NULL FOREIGN KEY REFERENCES dbo.Areas(AreaId),
    DrainId INT NULL FOREIGN KEY REFERENCES dbo.Drains(DrainId),
    RiskScore FLOAT NOT NULL,
    RiskLevel INT NOT NULL,
    RainfallContribution FLOAT NOT NULL,
    HistoricalDensityContribution FLOAT NOT NULL,
    DrainHealthContribution FLOAT NOT NULL,
    ActiveIncidentsContribution FLOAT NOT NULL,
    Explanation NVARCHAR(600) NOT NULL,
    PredictedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ValidUntil DATETIME2 NOT NULL,
    IsSampleData BIT NOT NULL DEFAULT 0
);

IF OBJECT_ID('dbo.RiskUpdateLogs', 'U') IS NULL
CREATE TABLE dbo.RiskUpdateLogs (
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    AreaId INT NOT NULL FOREIGN KEY REFERENCES dbo.Areas(AreaId),
    PreviousRiskScore FLOAT NOT NULL,
    NewRiskScore FLOAT NOT NULL,
    TriggerEvent NVARCHAR(200) NOT NULL,
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
