using DrainGuard.Models;

namespace DrainGuard.ViewModels
{
    public class HomeLandingViewModel
    {
        public int TotalReports { get; set; }
        public int ActiveCriticalReports { get; set; }
        public int CompletedTasks { get; set; }
        public int ActivePilotAreas { get; set; }
        public bool HasSampleData { get; set; }
        public List<Area> PilotAreas { get; set; } = new();
        public List<ReportListItemViewModel> RecentReports { get; set; } = new();
    }

    public class CitizenDashboardViewModel
    {
        public string CitizenName { get; set; } = string.Empty;
        public int MyTotalReports { get; set; }
        public int MyActiveReports { get; set; }
        public int MyCompletedReports { get; set; }
        public int UnreadNotifications { get; set; }
        public List<ReportListItemViewModel> MyReports { get; set; } = new();
        public List<NearbyReportViewModel> NearbyReports { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
    }

    public class AdminDashboardViewModel
    {
        public int TotalReports { get; set; }
        public int CriticalAndHighReports { get; set; }
        public int UnassignedReports { get; set; }
        public int ActiveCleaningTeams { get; set; }
        public int CompletedTasks { get; set; }
        public int PossibleDuplicatesCount { get; set; }

        public AdminFilterViewModel Filter { get; set; } = new();
        public List<Area> Areas { get; set; } = new();
        public List<CleaningTeam> Teams { get; set; } = new();
        public List<ReportListItemViewModel> PriorityQueue { get; set; } = new();
        public Dictionary<string, int> AreaReportCounts { get; set; } = new();
    }

    public class CleanerDashboardViewModel
    {
        public string CleanerName { get; set; } = string.Empty;
        public string? TeamName { get; set; }
        public int AssignedCount { get; set; }
        public int InProgressCount { get; set; }
        public int CompletedCount { get; set; }
        public List<TaskSummaryViewModel> Tasks { get; set; } = new();
    }

    public class SupervisorDashboardViewModel
    {
        public string SupervisorName { get; set; } = string.Empty;
        public int PendingVerificationCount { get; set; }
        public int OverdueOrBlockedCount { get; set; }
        public int ActiveTeamsCount { get; set; }
        public int CompletedThisWeekCount { get; set; }
        public List<TaskSummaryViewModel> PendingVerificationTasks { get; set; } = new();
        public List<TaskSummaryViewModel> OverdueOrBlockedTasks { get; set; } = new();
        public List<TaskSummaryViewModel> RecentCompletedTasks { get; set; } = new();
        public List<TeamWorkloadDto> TeamWorkloads { get; set; } = new();
    }

    public class TeamWorkloadDto
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string AssignedZone { get; set; } = string.Empty;
        public int ActiveTasks { get; set; }
        public int PendingVerification { get; set; }
        public int CompletedTasks { get; set; }
    }
}
