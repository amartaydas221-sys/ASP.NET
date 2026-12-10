namespace DrainGuard.Models
{
    public static class AppRoles
    {
        public const string Citizen = "Citizen";
        public const string Admin = "Admin";
        public const string Cleaner = "Cleaner";
        public const string Supervisor = "Supervisor";
    }

    public enum WaterDepthLevel
    {
        AnkleDeep = 1,
        KneeDeep = 2,
        WaistDeep = 3,
        SevereFlood = 4,
        Unknown = 0
    }

    public enum RoadAccessibilityLevel
    {
        Passable = 1,
        Difficult = 2,
        Impassable = 3
    }

    public enum ReportSeverity
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    public enum ReportStatus
    {
        Submitted = 1,
        Verified = 2,
        Assigned = 3,
        InProgress = 4,
        PendingVerification = 5,
        Completed = 6,
        Rejected = 7,
        Escalated = 8
    }

    public enum PriorityCategory
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    public enum DrainCondition
    {
        Good = 1,
        PartiallyBlocked = 2,
        SeverelyBlocked = 3,
        Damaged = 4
    }

    public enum CleaningTaskStatus
    {
        Assigned = 1,
        InProgress = 2,
        PendingVerification = 3,
        Completed = 4,
        Rejected = 5,
        Blocked = 6,
        Escalated = 7
    }

    public enum TaskImageType
    {
        Before = 1,
        After = 2,
        Evidence = 3
    }

    public enum RiskLevel
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    public enum AlertLevel
    {
        Info = 1,
        Warning = 2,
        Critical = 3
    }

    public enum AlertType
    {
        StatusUpdate = 1,
        HeavyRainRisk = 2,
        NearbyWaterlogging = 3,
        SystemBroadcast = 4
    }

    public enum CrewAvailabilityStatus
    {
        Available = 1,
        Deployed = 2,
        Standby = 3,
        OffDuty = 4
    }
}
