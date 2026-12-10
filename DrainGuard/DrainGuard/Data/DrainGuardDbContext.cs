using DrainGuard.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DrainGuard.Data
{
    public class DrainGuardDbContext : IdentityDbContext<ApplicationUser>
    {
        public DrainGuardDbContext(DbContextOptions<DrainGuardDbContext> options)
            : base(options)
        {
        }

        public DbSet<Area> Areas => Set<Area>();
        public DbSet<Drain> Drains => Set<Drain>();
        public DbSet<WaterloggingReport> WaterloggingReports => Set<WaterloggingReport>();
        public DbSet<ReportImage> ReportImages => Set<ReportImage>();
        public DbSet<ImageAnalysisResult> ImageAnalysisResults => Set<ImageAnalysisResult>();
        public DbSet<CleaningTeam> CleaningTeams => Set<CleaningTeam>();
        public DbSet<CleaningTask> CleaningTasks => Set<CleaningTask>();
        public DbSet<TaskImage> TaskImages => Set<TaskImage>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<ReportStatusHistory> ReportStatusHistories => Set<ReportStatusHistory>();
        public DbSet<PriorityScoreAudit> PriorityScoreAudits => Set<PriorityScoreAudit>();
        public DbSet<WeatherObservation> WeatherObservations => Set<WeatherObservation>();
        public DbSet<WaterloggingRiskPrediction> WaterloggingRiskPredictions => Set<WaterloggingRiskPrediction>();
        public DbSet<RiskUpdateLog> RiskUpdateLogs => Set<RiskUpdateLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(entity =>
            {
                entity.HasOne(u => u.CleaningTeam)
                    .WithMany(t => t.Members)
                    .HasForeignKey(u => u.CleaningTeamId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<Area>(entity =>
            {
                entity.HasIndex(a => new { a.AreaName, a.WardNumber }).IsUnique();
            });

            builder.Entity<Drain>(entity =>
            {
                entity.HasIndex(d => d.ReferenceCode).IsUnique();
                entity.HasOne(d => d.Area)
                    .WithMany(a => a.Drains)
                    .HasForeignKey(d => d.AreaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<WaterloggingReport>(entity =>
            {
                entity.HasIndex(r => new { r.Status, r.PriorityScore });
                entity.HasIndex(r => new { r.AreaId, r.CreatedAt });
                entity.HasIndex(r => new { r.Latitude, r.Longitude });

                entity.HasOne(r => r.User)
                    .WithMany(u => u.Reports)
                    .HasForeignKey(r => r.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Area)
                    .WithMany(a => a.Reports)
                    .HasForeignKey(r => r.AreaId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Drain)
                    .WithMany(d => d.Reports)
                    .HasForeignKey(r => r.DrainId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<ReportImage>(entity =>
            {
                entity.HasOne(i => i.Report)
                    .WithMany(r => r.Images)
                    .HasForeignKey(i => i.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ImageAnalysisResult>(entity =>
            {
                entity.HasOne(a => a.ReportImage)
                    .WithOne(i => i.AnalysisResult)
                    .HasForeignKey<ImageAnalysisResult>(a => a.ReportImageId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<CleaningTeam>(entity =>
            {
                entity.HasOne(t => t.Supervisor)
                    .WithMany()
                    .HasForeignKey(t => t.SupervisorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<CleaningTask>(entity =>
            {
                entity.HasIndex(t => new { t.Status, t.PriorityScore });

                entity.HasOne(t => t.Report)
                    .WithMany(r => r.CleaningTasks)
                    .HasForeignKey(t => t.ReportId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Team)
                    .WithMany(team => team.Tasks)
                    .HasForeignKey(t => t.TeamId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.AssignedBy)
                    .WithMany()
                    .HasForeignKey(t => t.AssignedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.VerifiedBy)
                    .WithMany()
                    .HasForeignKey(t => t.VerifiedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<TaskImage>(entity =>
            {
                entity.HasOne(i => i.Task)
                    .WithMany(t => t.TaskImages)
                    .HasForeignKey(i => i.TaskId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Notification>(entity =>
            {
                entity.HasIndex(n => new { n.UserId, n.IsRead });
                entity.HasOne(n => n.User)
                    .WithMany(u => u.Notifications)
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ReportStatusHistory>(entity =>
            {
                entity.HasOne(h => h.Report)
                    .WithMany(r => r.StatusHistory)
                    .HasForeignKey(h => h.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(h => h.ChangedBy)
                    .WithMany()
                    .HasForeignKey(h => h.ChangedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<PriorityScoreAudit>(entity =>
            {
                entity.HasOne(a => a.Report)
                    .WithMany(r => r.PriorityAudits)
                    .HasForeignKey(a => a.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<WeatherObservation>(entity =>
            {
                entity.HasIndex(w => w.ObservedAt);
                entity.HasOne(w => w.Area)
                    .WithMany()
                    .HasForeignKey(w => w.AreaId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<WaterloggingRiskPrediction>(entity =>
            {
                entity.HasIndex(p => new { p.AreaId, p.PredictedAt });
                entity.HasOne(p => p.Area)
                    .WithMany()
                    .HasForeignKey(p => p.AreaId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(p => p.Drain)
                    .WithMany()
                    .HasForeignKey(p => p.DrainId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<RiskUpdateLog>(entity =>
            {
                entity.HasIndex(l => l.UpdatedAt);
                entity.HasOne(l => l.Area)
                    .WithMany()
                    .HasForeignKey(l => l.AreaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
