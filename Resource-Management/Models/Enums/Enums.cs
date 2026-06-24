namespace Resource_Management.Models.Enums
{
    public enum UserStatus
    {
        FullTime,
        PartTime,
        Contractor,
        Consultant
    }

    public enum ProjectStatus
    {
        Active,
        Planning,
        Onhold,
        Completed
    }

    public enum ScopeStatus
    {
        NotStarted,
        InProgress,
        Completed
    }

    public enum MilestoneStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Delayed
    }

    public enum ActionPriority
    {
        HIGH,
        MEDIUM,
        LOW
    }

    public enum ActionStatus
    {
        Open,
        InProgress,
        Closed
    }
    public enum ProjectTaskStatus
    {
        NotStarted,
        Ongoing,
        Completed
    }
    public enum TaskPriority
    {
        HIGH,
        MEDIUM,
        NONE
    }

    public enum TaskStage
    {
        DEVELOPMENT,
        TESTING,
        PRODUCTION,
        NONE
    }

    public enum InvoiceStatus
    {
        Pending,
        Paid,
        Overdue,
        Partial
    }

    public enum ReceivableStatus
    {
        Open,
        Partial,
        Closed
    }

    public enum AttendanceStatus
    {
        Present,
        Absent,
        HalfDay,
        WorkFromHome,
        OnLeave
    }

    public enum LeaveType
    {
        Casual,
        Sick,
        Earned,
        LossOfPay,
        Other
    }

    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public enum AnnouncementPriority
    {
        Normal,
        Important,
        Critical
    }
}
