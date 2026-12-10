using DrainGuard.Models;
using DrainGuard.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace DrainGuard.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<DrainGuardDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var priorityService = services.GetRequiredService<IPriorityService>();
            var imageAnalysisService = services.GetRequiredService<IImageAnalysisService>();
            var riskService = services.GetRequiredService<IRiskPredictionService>();

            var creator = context.Database.GetService<IRelationalDatabaseCreator>();
            if (await context.Database.CanConnectAsync())
            {
                if (!await creator.HasTablesAsync())
                {
                    await creator.CreateTablesAsync();
                }
            }
            else
            {
                await context.Database.EnsureCreatedAsync();
            }

            string[] roles = { AppRoles.Citizen, AppRoles.Admin, AppRoles.Cleaner, AppRoles.Supervisor };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            if (!await context.Areas.AnyAsync())
            {
                context.Areas.AddRange(
                    new Area
                    {
                        AreaName = "Mirpur",
                        ZoneName = "Zone 2 (Mirpur-10 & Kazipara)",
                        CityCorporation = "Dhaka North City Corporation (DNCC)",
                        WardNumber = "Ward 03",
                        CenterLatitude = 23.8069,
                        CenterLongitude = 90.3687,
                        PublicImportanceBaseline = 80,
                        IsActive = true,
                        IsSampleData = true
                    },
                    new Area
                    {
                        AreaName = "Mohammadpur",
                        ZoneName = "Zone 5 (Tajmahal Road & Bosila)",
                        CityCorporation = "Dhaka North City Corporation (DNCC)",
                        WardNumber = "Ward 31",
                        CenterLatitude = 23.7655,
                        CenterLongitude = 90.3587,
                        PublicImportanceBaseline = 75,
                        IsActive = true,
                        IsSampleData = true
                    },
                    new Area
                    {
                        AreaName = "Dhanmondi",
                        ZoneName = "Zone 1 (Satmasjid & Road 27)",
                        CityCorporation = "Dhaka South City Corporation (DSCC)",
                        WardNumber = "Ward 15",
                        CenterLatitude = 23.7461,
                        CenterLongitude = 90.3742,
                        PublicImportanceBaseline = 85,
                        IsActive = true,
                        IsSampleData = true
                    },
                    new Area
                    {
                        AreaName = "Uttara",
                        ZoneName = "Zone 1 (Sector 3 & Sector 7)",
                        CityCorporation = "Dhaka North City Corporation (DNCC)",
                        WardNumber = "Ward 01",
                        CenterLatitude = 23.8759,
                        CenterLongitude = 90.3795,
                        PublicImportanceBaseline = 70,
                        IsActive = true,
                        IsSampleData = true
                    }
                );
                await context.SaveChangesAsync();
            }

            var mirpur = await context.Areas.FirstAsync(a => a.AreaName == "Mirpur");
            var mohammadpur = await context.Areas.FirstAsync(a => a.AreaName == "Mohammadpur");
            var dhanmondi = await context.Areas.FirstAsync(a => a.AreaName == "Dhanmondi");
            var uttara = await context.Areas.FirstAsync(a => a.AreaName == "Uttara");

            var admin = await EnsureUserAsync(userManager, "admin@drainguard.bd", "Admin123!", "Tariq Mahmud", "+8801711000001", AppRoles.Admin, true);
            var supervisor = await EnsureUserAsync(userManager, "supervisor@drainguard.bd", "Supervisor123!", "Farhana Kabir", "+8801711000002", AppRoles.Supervisor, true);
            var cleaner1 = await EnsureUserAsync(userManager, "cleaner@drainguard.bd", "Cleaner123!", "Rafiqul Islam", "+8801711000003", AppRoles.Cleaner, true);
            var cleaner2 = await EnsureUserAsync(userManager, "cleaner2@drainguard.bd", "Cleaner123!", "Kamrul Hasan", "+8801711000004", AppRoles.Cleaner, true);
            var citizen1 = await EnsureUserAsync(userManager, "citizen@drainguard.bd", "Citizen123!", "Nusrat Jahan", "+8801711000005", AppRoles.Citizen, true);
            var citizen2 = await EnsureUserAsync(userManager, "citizen2@drainguard.bd", "Citizen123!", "Mehedi Hasan", "+8801711000006", AppRoles.Citizen, true);

            if (!await context.CleaningTeams.AnyAsync())
            {
                var teamAlpha = new CleaningTeam
                {
                    TeamName = "DNCC Rapid Drain Unit - Mirpur",
                    SupervisorId = supervisor.Id,
                    ContactNumber = "+8801711-220101",
                    AssignedZone = "Mirpur & Uttara",
                    VehicleCode = "DNCC-JET-04",
                    AvailabilityStatus = CrewAvailabilityStatus.Deployed,
                    CapacityPerShift = 5,
                    IsActive = true,
                    IsSampleData = true
                };
                var teamBeta = new CleaningTeam
                {
                    TeamName = "DSCC/DNCC Central Unit - Dhanmondi",
                    SupervisorId = supervisor.Id,
                    ContactNumber = "+8801711-220202",
                    AssignedZone = "Dhanmondi & Mohammadpur",
                    VehicleCode = "DSCC-VAC-09",
                    AvailabilityStatus = CrewAvailabilityStatus.Available,
                    CapacityPerShift = 4,
                    IsActive = true,
                    IsSampleData = true
                };

                context.CleaningTeams.AddRange(teamAlpha, teamBeta);
                await context.SaveChangesAsync();

                cleaner1.CleaningTeamId = teamAlpha.TeamId;
                cleaner2.CleaningTeamId = teamBeta.TeamId;
                await userManager.UpdateAsync(cleaner1);
                await userManager.UpdateAsync(cleaner2);
            }

            var firstTeam = await context.CleaningTeams.OrderBy(t => t.TeamId).FirstAsync();
            var secondTeam = await context.CleaningTeams.OrderBy(t => t.TeamId).Skip(1).FirstOrDefaultAsync() ?? firstTeam;

            if (!await context.Drains.AnyAsync())
            {
                context.Drains.AddRange(
                    new Drain
                    {
                        AreaId = mirpur.AreaId,
                        ReferenceCode = "DRN-MIR-010",
                        DrainName = "Mirpur-10 Golchattar Box Culvert",
                        Latitude = 23.8069,
                        Longitude = 90.3687,
                        DrainType = "Box Culvert",
                        Condition = DrainCondition.SeverelyBlocked,
                        HealthScore = 24,
                        BlockageRiskFactor = 76,
                        LastInspectionDate = DateTime.UtcNow.AddDays(-12),
                        LastCleanedAt = DateTime.UtcNow.AddDays(-45),
                        IsSampleData = true
                    },
                    new Drain
                    {
                        AreaId = dhanmondi.AreaId,
                        ReferenceCode = "DRN-DHN-027",
                        DrainName = "Dhanmondi Road 27 Storm Line",
                        Latitude = 23.7512,
                        Longitude = 90.3765,
                        DrainType = "Storm Drain",
                        Condition = DrainCondition.PartiallyBlocked,
                        HealthScore = 48,
                        BlockageRiskFactor = 52,
                        LastInspectionDate = DateTime.UtcNow.AddDays(-7),
                        LastCleanedAt = DateTime.UtcNow.AddDays(-20),
                        IsSampleData = true
                    },
                    new Drain
                    {
                        AreaId = mohammadpur.AreaId,
                        ReferenceCode = "DRN-MOH-014",
                        DrainName = "Asad Avenue Roadside Catchpit",
                        Latitude = 23.7607,
                        Longitude = 90.3672,
                        DrainType = "Catchpit Drain",
                        Condition = DrainCondition.PartiallyBlocked,
                        HealthScore = 54,
                        BlockageRiskFactor = 46,
                        LastInspectionDate = DateTime.UtcNow.AddDays(-5),
                        LastCleanedAt = DateTime.UtcNow.AddDays(-18),
                        IsSampleData = true
                    },
                    new Drain
                    {
                        AreaId = uttara.AreaId,
                        ReferenceCode = "DRN-UTT-007",
                        DrainName = "Uttara Sector 7 Lake Outfall",
                        Latitude = 23.8698,
                        Longitude = 90.3982,
                        DrainType = "Open Canal Outfall",
                        Condition = DrainCondition.Good,
                        HealthScore = 88,
                        BlockageRiskFactor = 12,
                        LastInspectionDate = DateTime.UtcNow.AddDays(-3),
                        LastCleanedAt = DateTime.UtcNow.AddDays(-1),
                        IsSampleData = true
                    }
                );
                await context.SaveChangesAsync();
            }

            var mirpurDrain = await context.Drains.FirstAsync(d => d.ReferenceCode == "DRN-MIR-010");
            var dhanmondiDrain = await context.Drains.FirstAsync(d => d.ReferenceCode == "DRN-DHN-027");
            var mohammadpurDrain = await context.Drains.FirstAsync(d => d.ReferenceCode == "DRN-MOH-014");
            var uttaraDrain = await context.Drains.FirstAsync(d => d.ReferenceCode == "DRN-UTT-007");

            if (!await context.WaterloggingReports.AnyAsync())
            {
                var r1 = new WaterloggingReport
                {
                    UserId = citizen1.Id,
                    AreaId = mirpur.AreaId,
                    DrainId = mirpurDrain.DrainId,
                    Latitude = 23.8072,
                    Longitude = 90.3690,
                    Address = "Mirpur-10 Circle, Begum Rokeya Sarani, Dhaka",
                    Description = "Heavy plastic waste and silt blocking catchpits near Mirpur-10 metro station. Knee-to-waist waterlogging blocking bus lane.",
                    EstimatedWaterDepth = WaterDepthLevel.WaistDeep,
                    EstimatedDepthInches = 24,
                    RoadAccessibility = RoadAccessibilityLevel.Impassable,
                    LocationImportanceScore = 95,
                    Status = ReportStatus.Assigned,
                    IsVerified = true,
                    LocationConsentGiven = true,
                    CreatedAt = DateTime.UtcNow.AddHours(-16),
                    VerifiedAt = DateTime.UtcNow.AddHours(-14),
                    IsSampleData = true
                };

                var r2 = new WaterloggingReport
                {
                    UserId = citizen2.Id,
                    AreaId = dhanmondi.AreaId,
                    DrainId = dhanmondiDrain.DrainId,
                    Latitude = 23.7514,
                    Longitude = 90.3768,
                    Address = "Dhanmondi Road 27 (Near Rapa Plaza), Dhaka",
                    Description = "Knee-deep rainwater pooling along Road 27 junction after afternoon shower; vehicles moving very slowly.",
                    EstimatedWaterDepth = WaterDepthLevel.KneeDeep,
                    EstimatedDepthInches = 14,
                    RoadAccessibility = RoadAccessibilityLevel.Difficult,
                    LocationImportanceScore = 88,
                    Status = ReportStatus.PendingVerification,
                    IsVerified = true,
                    LocationConsentGiven = true,
                    CreatedAt = DateTime.UtcNow.AddHours(-9),
                    VerifiedAt = DateTime.UtcNow.AddHours(-8),
                    IsSampleData = true
                };

                var r3 = new WaterloggingReport
                {
                    UserId = citizen1.Id,
                    AreaId = mohammadpur.AreaId,
                    DrainId = mohammadpurDrain.DrainId,
                    Latitude = 23.7658,
                    Longitude = 90.3591,
                    Address = "Tajmahal Road Market Front, Mohammadpur, Dhaka",
                    Description = "Overflowing street grate clogged with kitchen market waste and polythene bags.",
                    EstimatedWaterDepth = WaterDepthLevel.KneeDeep,
                    EstimatedDepthInches = 11,
                    RoadAccessibility = RoadAccessibilityLevel.Difficult,
                    LocationImportanceScore = 76,
                    Status = ReportStatus.Submitted,
                    IsVerified = false,
                    LocationConsentGiven = true,
                    CreatedAt = DateTime.UtcNow.AddHours(-3),
                    IsSampleData = true
                };

                var r4 = new WaterloggingReport
                {
                    UserId = citizen2.Id,
                    AreaId = uttara.AreaId,
                    DrainId = uttaraDrain.DrainId,
                    Latitude = 23.8695,
                    Longitude = 90.3980,
                    Address = "Sector 7, Road 12, Uttara, Dhaka",
                    Description = "Ankle-deep standing water near school gate; drain grate cleaned by team.",
                    EstimatedWaterDepth = WaterDepthLevel.AnkleDeep,
                    EstimatedDepthInches = 5,
                    RoadAccessibility = RoadAccessibilityLevel.Passable,
                    LocationImportanceScore = 70,
                    Status = ReportStatus.Completed,
                    IsVerified = true,
                    LocationConsentGiven = true,
                    CreatedAt = DateTime.UtcNow.AddHours(-36),
                    VerifiedAt = DateTime.UtcNow.AddHours(-34),
                    IsSampleData = true
                };

                var drainMap = new Dictionary<int, double>
                {
                    [mirpurDrain.DrainId] = mirpurDrain.HealthScore,
                    [dhanmondiDrain.DrainId] = dhanmondiDrain.HealthScore,
                    [mohammadpurDrain.DrainId] = mohammadpurDrain.HealthScore,
                    [uttaraDrain.DrainId] = uttaraDrain.HealthScore
                };

                var seededReports = new[] { r1, r2, r3, r4 };
                foreach (var r in seededReports)
                {
                    double? health = r.DrainId.HasValue && drainMap.TryGetValue(r.DrainId.Value, out var h) ? h : null;
                    var breakdown = priorityService.CalculatePriority(r, r.IsVerified ? 2 : 0, null, health);
                    r.PriorityScore = breakdown.TotalScore;
                    r.PriorityCategory = breakdown.Category;
                    r.Severity = breakdown.SuggestedSeverity;
                }

                context.WaterloggingReports.AddRange(seededReports);
                await context.SaveChangesAsync();

                var img1 = new ReportImage { ReportId = r1.ReportId, ImagePath = "/images/sample-waterlogging-1.svg", OriginalFileName = "sample-mirpur-flood.svg", UploadedAt = r1.CreatedAt };
                var img2 = new ReportImage { ReportId = r2.ReportId, ImagePath = "/images/sample-waterlogging-2.svg", OriginalFileName = "sample-dhanmondi-drain.svg", UploadedAt = r2.CreatedAt };
                var img3 = new ReportImage { ReportId = r3.ReportId, ImagePath = "/images/sample-waterlogging-1.svg", OriginalFileName = "sample-mohammadpur-grate.svg", UploadedAt = r3.CreatedAt };
                context.ReportImages.AddRange(img1, img2, img3);
                await context.SaveChangesAsync();

                await imageAnalysisService.AnalyzeReportImageAsync(img1.ImageId, img1.ImagePath, r1.Description);
                await imageAnalysisService.AnalyzeReportImageAsync(img2.ImageId, img2.ImagePath, r2.Description);
                await imageAnalysisService.AnalyzeReportImageAsync(img3.ImageId, img3.ImagePath, r3.Description);

                var t1 = new CleaningTask
                {
                    ReportId = r1.ReportId,
                    TeamId = firstTeam.TeamId,
                    AssignedById = admin.Id,
                    PriorityScore = r1.PriorityScore,
                    AssignedAt = DateTime.UtcNow.AddHours(-13),
                    TargetCompletionAt = DateTime.UtcNow.AddHours(6),
                    Status = CleaningTaskStatus.InProgress,
                    IsSampleData = true
                };

                var t2 = new CleaningTask
                {
                    ReportId = r2.ReportId,
                    TeamId = secondTeam.TeamId,
                    AssignedById = admin.Id,
                    PriorityScore = r2.PriorityScore,
                    AssignedAt = DateTime.UtcNow.AddHours(-7),
                    TargetCompletionAt = DateTime.UtcNow.AddHours(4),
                    CompletedAt = DateTime.UtcNow.AddHours(-1),
                    Status = CleaningTaskStatus.PendingVerification,
                    CompletionNotes = "Removed 3 bags of plastic waste and cleared catchpit inlet at Road 27.",
                    IsSampleData = true
                };

                var t3 = new CleaningTask
                {
                    ReportId = r4.ReportId,
                    TeamId = firstTeam.TeamId,
                    AssignedById = admin.Id,
                    PriorityScore = r4.PriorityScore,
                    AssignedAt = DateTime.UtcNow.AddHours(-32),
                    TargetCompletionAt = DateTime.UtcNow.AddHours(-20),
                    CompletedAt = DateTime.UtcNow.AddHours(-22),
                    Status = CleaningTaskStatus.Completed,
                    CompletionNotes = "Cleared leaf litter and mud from Sector 7 outfall grate.",
                    VerifiedById = supervisor.Id,
                    VerifiedAt = DateTime.UtcNow.AddHours(-20),
                    VerificationNotes = "Verified after-cleaning photo. Water drained completely.",
                    IsSampleData = true
                };

                context.CleaningTasks.AddRange(t1, t2, t3);
                await context.SaveChangesAsync();

                context.TaskImages.AddRange(
                    new TaskImage { TaskId = t2.TaskId, ImagePath = "/images/sample-before-clean.svg", ImageType = TaskImageType.Before, Caption = "Before Cleaning", UploadedAt = t2.AssignedAt.AddHours(1) },
                    new TaskImage { TaskId = t2.TaskId, ImagePath = "/images/sample-after-clean.svg", ImageType = TaskImageType.After, Caption = "After Cleaning", UploadedAt = t2.CompletedAt!.Value },
                    new TaskImage { TaskId = t3.TaskId, ImagePath = "/images/sample-before-clean.svg", ImageType = TaskImageType.Before, Caption = "Before Cleaning", UploadedAt = t3.AssignedAt.AddHours(1) },
                    new TaskImage { TaskId = t3.TaskId, ImagePath = "/images/sample-after-clean.svg", ImageType = TaskImageType.After, Caption = "After Cleaning", UploadedAt = t3.CompletedAt!.Value }
                );

                context.ReportStatusHistories.AddRange(
                    new ReportStatusHistory { ReportId = r1.ReportId, PreviousStatus = ReportStatus.Submitted, NewStatus = ReportStatus.Verified, ChangedById = admin.Id, ChangedAt = r1.VerifiedAt!.Value, Notes = "Report verified by admin." },
                    new ReportStatusHistory { ReportId = r1.ReportId, PreviousStatus = ReportStatus.Verified, NewStatus = ReportStatus.Assigned, ChangedById = admin.Id, ChangedAt = t1.AssignedAt, Notes = "Assigned to DNCC Rapid Drain Unit - Mirpur." },
                    new ReportStatusHistory { ReportId = r2.ReportId, PreviousStatus = ReportStatus.Assigned, NewStatus = ReportStatus.PendingVerification, ChangedById = cleaner2.Id, ChangedAt = t2.CompletedAt!.Value, Notes = "Field cleaning submitted for supervisor verification." },
                    new ReportStatusHistory { ReportId = r4.ReportId, PreviousStatus = ReportStatus.PendingVerification, NewStatus = ReportStatus.Completed, ChangedById = supervisor.Id, ChangedAt = t3.VerifiedAt!.Value, Notes = "Supervisor verified completion evidence." }
                );

                foreach (var r in seededReports)
                {
                    double? health = r.DrainId.HasValue && drainMap.TryGetValue(r.DrainId.Value, out var h) ? h : null;
                    var b = priorityService.CalculatePriority(r, r.IsVerified ? 2 : 0, null, health);
                    context.PriorityScoreAudits.Add(new PriorityScoreAudit
                    {
                        ReportId = r.ReportId,
                        WaterDepthScore = b.WaterDepthScore,
                        RoadAccessibilityScore = b.RoadAccessibilityScore,
                        VerifiedReportScore = b.VerifiedReportScore,
                        DurationScore = b.DurationScore,
                        LocationImportanceScore = b.LocationImportanceScore,
                        TotalScore = b.TotalScore,
                        DuplicateCount = b.VerifiedDuplicateCount,
                        CalculatedAt = r.CreatedAt,
                        Reason = "Initial priority calculation"
                    });
                }

                context.Notifications.AddRange(
                    new Notification { UserId = citizen1.Id, ReportId = r1.ReportId, TaskId = t1.TaskId, AreaId = mirpur.AreaId, Title = "Team Dispatched", AlertLevel = AlertLevel.Info, AlertType = AlertType.StatusUpdate, Message = "Your Mirpur-10 waterlogging report has been assigned to DNCC Rapid Drain Unit - Mirpur.", CreatedAt = t1.AssignedAt },
                    new Notification { UserId = citizen2.Id, ReportId = r4.ReportId, TaskId = t3.TaskId, AreaId = uttara.AreaId, Title = "Work Completed", AlertLevel = AlertLevel.Info, AlertType = AlertType.StatusUpdate, Message = "Your Uttara Sector 7 report is marked Completed after supervisor verification.", CreatedAt = t3.VerifiedAt!.Value },
                    new Notification { UserId = supervisor.Id, ReportId = r2.ReportId, TaskId = t2.TaskId, AreaId = dhanmondi.AreaId, Title = "Verification Needed", AlertLevel = AlertLevel.Warning, AlertType = AlertType.StatusUpdate, Message = "Task #2 (Dhanmondi Road 27) is waiting for your before/after verification.", CreatedAt = t2.CompletedAt!.Value },
                    new Notification { UserId = citizen1.Id, AreaId = mirpur.AreaId, Title = "Monsoon Waterlogging Alert", AlertLevel = AlertLevel.Critical, AlertType = AlertType.HeavyRainRisk, Message = "Heavy rainfall forecast for Mirpur Zone 2. Avoid Mirpur-10 culvert lane where waterlogging is active.", CreatedAt = DateTime.UtcNow.AddHours(-2) }
                );

                await context.SaveChangesAsync();
            }

            if (!await context.WeatherObservations.AnyAsync())
            {
                context.WeatherObservations.Add(new WeatherObservation
                {
                    AreaId = null,
                    Source = "Dhaka Monsoon Station",
                    RainfallMmPerHour = 18.4,
                    ForecastNext3HoursMm = 34.0,
                    TemperatureCelsius = 28.8,
                    HumidityPercent = 89.0,
                    WindSpeedKmh = 16.5,
                    WeatherCondition = "Moderate-to-Heavy Monsoon Rain",
                    IsHeavyRainAlert = true,
                    ObservedAt = DateTime.UtcNow,
                    IsSampleData = true
                });
                await context.SaveChangesAsync();
            }

            if (!await context.WaterloggingRiskPredictions.AnyAsync())
            {
                await riskService.RecalculateAllAreaRisksAsync("Initial System Startup Baseline");
            }
        }

        private static async Task<ApplicationUser> EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string fullName,
            string phone,
            string role,
            bool isSample)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName,
                    PhoneNumber = phone,
                    RoleName = role,
                    IsActive = true,
                    IsSampleData = isSample,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to seed user {email}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }

            return user;
        }
    }
}
