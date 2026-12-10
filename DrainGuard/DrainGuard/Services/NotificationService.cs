using DrainGuard.Data;
using DrainGuard.Models;
using Microsoft.EntityFrameworkCore;

namespace DrainGuard.Services
{
    public interface INotificationService
    {
        Task NotifyUserAsync(
            string userId,
            string message,
            int? reportId = null,
            int? taskId = null,
            string title = "DrainGuard Alert",
            AlertLevel level = AlertLevel.Info,
            AlertType type = AlertType.StatusUpdate,
            int? areaId = null);

        Task<int> BroadcastAreaAlertAsync(
            int? areaId,
            string title,
            string message,
            AlertLevel level,
            AlertType type);
    }

    public class NotificationService : INotificationService
    {
        private readonly DrainGuardDbContext _context;

        public NotificationService(DrainGuardDbContext context)
        {
            _context = context;
        }

        public async Task NotifyUserAsync(
            string userId,
            string message,
            int? reportId = null,
            int? taskId = null,
            string title = "DrainGuard Alert",
            AlertLevel level = AlertLevel.Info,
            AlertType type = AlertType.StatusUpdate,
            int? areaId = null)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(message))
                return;

            _context.Notifications.Add(new Notification
            {
                UserId = userId,
                ReportId = reportId,
                TaskId = taskId,
                AreaId = areaId,
                Title = title.Length > 115 ? title[..115] : title,
                AlertLevel = level,
                AlertType = type,
                Message = message.Length > 490 ? message[..490] : message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
        }

        public async Task<int> BroadcastAreaAlertAsync(
            int? areaId,
            string title,
            string message,
            AlertLevel level,
            AlertType type)
        {
            IQueryable<string> userIdsQuery;

            if (areaId.HasValue)
            {
                var reportersInArea = await _context.WaterloggingReports
                    .Where(r => r.AreaId == areaId.Value)
                    .Select(r => r.UserId)
                    .Distinct()
                    .ToListAsync();

                var staffUsers = await _context.Users
                    .Where(u => u.IsActive && (u.RoleName == AppRoles.Admin || u.RoleName == AppRoles.Supervisor || u.RoleName == AppRoles.Cleaner || u.RoleName == AppRoles.Citizen))
                    .Select(u => u.Id)
                    .ToListAsync();

                var targets = reportersInArea.Union(staffUsers).Distinct().ToList();
                foreach (var uid in targets)
                {
                    _context.Notifications.Add(new Notification
                    {
                        UserId = uid,
                        AreaId = areaId,
                        Title = title,
                        AlertLevel = level,
                        AlertType = type,
                        Message = message.Length > 490 ? message[..490] : message,
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                await _context.SaveChangesAsync();
                return targets.Count;
            }
            else
            {
                userIdsQuery = _context.Users.Where(u => u.IsActive).Select(u => u.Id);
                var targets = await userIdsQuery.ToListAsync();
                foreach (var uid in targets)
                {
                    _context.Notifications.Add(new Notification
                    {
                        UserId = uid,
                        Title = title,
                        AlertLevel = level,
                        AlertType = type,
                        Message = message.Length > 490 ? message[..490] : message,
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                await _context.SaveChangesAsync();
                return targets.Count;
            }
        }
    }
}
