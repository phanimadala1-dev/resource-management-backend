using System;
using System.Collections.Generic;
using Resource_Management.Models.Enums;

namespace Resource_Management.DTOs.Management
{
    public class ScopeSubPointDto
    {
        public int Id { get; set; }
        public string SubText { get; set; } = string.Empty;
        public bool IsDone { get; set; }
        public int OrderIndex { get; set; }
    }

    public class ScopeDto
    {
        public int ScopeId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
        public byte Progress { get; set; }
        public ScopeStatus Status { get; set; }
        public int OrderIndex { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatorName { get; set; }
        public List<ScopeSubPointDto> SubPoints { get; set; } = new List<ScopeSubPointDto>();
    }

    public class ScopeCreateDto
    {
        public int? ScopeId { get; set; }
        public int ProjectId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
        public ScopeStatus Status { get; set; } = ScopeStatus.NotStarted;
        public int OrderIndex { get; set; }
        public List<string> SubPoints { get; set; } = new List<string>();
    }

    public class MilestoneDto
    {
        public int MilestoneId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string MilestoneName { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public DateTime? DueDate { get; set; }
        public MilestoneStatus Status { get; set; }
        public byte Progress { get; set; }
        public int? LinkedScope { get; set; }
        public string? LinkedScopeTitle { get; set; }
        public int OrderIndex { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatorName { get; set; }
    }

    public class MilestoneCreateDto
    {
        public int? MilestoneId { get; set; }
        public int ProjectId { get; set; }
        public string MilestoneName { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public DateTime? DueDate { get; set; }
        public MilestoneStatus Status { get; set; } = MilestoneStatus.NotStarted;
        public int? LinkedScope { get; set; }
        public int OrderIndex { get; set; }
    }

    public class TaskAssigneeDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ProjectTaskStatus IndStatus { get; set; }
    }

    public class TaskDto
    {
        public int TaskId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string TaskName { get; set; } = string.Empty;
        public ProjectTaskStatus Status { get; set; }
        public TaskPriority? Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public TaskStage? Stage { get; set; }
        public string? Department { get; set; }
        public string? RaisedBy { get; set; }
        public string? Responsible { get; set; }
        public byte Progress { get; set; }
        public int? ScopeId { get; set; }
        public string? ScopeTitle { get; set; }
        public int? MilestoneId { get; set; }
        public string? MilestoneName { get; set; }
        public string? Remarks { get; set; }
        public string? Attachments { get; set; }
        public string? Comments { get; set; }
        public string? Location { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatorName { get; set; }
        public List<TaskAssigneeDto> Assignees { get; set; } = new List<TaskAssigneeDto>();
    }

    public class TaskCreateDto
    {
        public int? TaskId { get; set; }
        public int ProjectId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.NotStarted;
        public TaskPriority? Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public TaskStage? Stage { get; set; }
        public string? Department { get; set; }
        public string? RaisedBy { get; set; }
        public string? Responsible { get; set; }
        public int? ScopeId { get; set; }
        public int? MilestoneId { get; set; }
        public string? Remarks { get; set; }
        public string? Attachments { get; set; }
        public string? Comments { get; set; }
        public string? Location { get; set; }
        public List<int> AssigneeUserIds { get; set; } = new List<int>();
    }

    public class ActionPointDto
    {
        public int ActionId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int? ScopeId { get; set; }
        public string? ScopeTitle { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? AssignedTo { get; set; }
        public string? AssignedUserName { get; set; }
        public ActionPriority? Priority { get; set; }
        public ActionStatus Status { get; set; }
        public DateTime? DueDate { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatorName { get; set; }
    }

    public class ActionPointCreateDto
    {
        public int? ActionId { get; set; }
        public int ProjectId { get; set; }
        public int? ScopeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? AssignedTo { get; set; }
        public ActionPriority? Priority { get; set; }
        public ActionStatus Status { get; set; } = ActionStatus.Open;
        public DateTime? DueDate { get; set; }
    }

    public class InvoiceDto
    {
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int? MilestoneId { get; set; }
        public string? MilestoneName { get; set; }
        public decimal Amount { get; set; }
        public DateTime? RaisedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public InvoiceStatus Status { get; set; }
        public string? Notes { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatorName { get; set; }
    }

    public class InvoiceCreateDto
    {
        public int? InvoiceId { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public int? MilestoneId { get; set; }
        public decimal Amount { get; set; }
        public DateTime? RaisedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
        public string? Notes { get; set; }
    }

    public class ReceivableDto
    {
        public int ReceivableId { get; set; }
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public decimal AmountDue { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime? DueDate { get; set; }
        public int DaysOverdue { get; set; }
        public ReceivableStatus Status { get; set; }
        public string? Notes { get; set; }
    }

    public class SalaryDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string MonthYear { get; set; } = string.Empty;
        public int? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public decimal Basic { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public string? Notes { get; set; }
    }

    public class SalaryCreateDto
    {
        public int? Id { get; set; }
        public int UserId { get; set; }
        public string MonthYear { get; set; } = string.Empty;
        public int? ProjectId { get; set; }
        public decimal Basic { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public string? Notes { get; set; }
    }

    public class AttendanceDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime AttDate { get; set; }
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Location { get; set; }
        public string? Notes { get; set; }
    }

    public class AttendanceCreateDto
    {
        public int? Id { get; set; }
        public int UserId { get; set; }
        public DateTime AttDate { get; set; }
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
        public string? Location { get; set; }
        public string? Notes { get; set; }
    }

    public class LeaveDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public LeaveType LeaveType { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string? Reason { get; set; }
        public LeaveStatus Status { get; set; }
        public int? ApprovedBy { get; set; }
        public string? ApproverName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class LeaveCreateDto
    {
        public int? Id { get; set; }
        public int UserId { get; set; }
        public LeaveType LeaveType { get; set; } = LeaveType.Casual;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string? Reason { get; set; }
    }

    public class LeaveActionDto
    {
        public LeaveStatus Status { get; set; }
    }

    public class ReportDto
    {
        public int ReportId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public DateTime ReportDate { get; set; }
        public string? Department { get; set; }
        public string UpdateText { get; set; } = string.Empty;
    }

    public class ReportCreateDto
    {
        public int? ReportId { get; set; }
        public int ProjectId { get; set; }
        public DateTime ReportDate { get; set; }
        public string? Department { get; set; }
        public string UpdateText { get; set; } = string.Empty;
    }

    public class AnnouncementDto
    {
        public int AnnId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public AnnouncementPriority Priority { get; set; }
        public string? TargetRoles { get; set; }
        public string? TargetBranches { get; set; }
        public bool IsPinned { get; set; }
        public int? PostedBy { get; set; }
        public string? PosterName { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AnnouncementCreateDto
    {
        public int? AnnId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public AnnouncementPriority Priority { get; set; } = AnnouncementPriority.Normal;
        public string? TargetRoles { get; set; }
        public string? TargetBranches { get; set; }
        public bool IsPinned { get; set; } = false;
        public DateTime? ExpiresAt { get; set; }
    }

    public class AuditLogDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserCode { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? IpAddress { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AuditLogCreateDto
    {
        public string Timestamp { get; set; } = string.Empty;
        public string ActorId { get; set; } = string.Empty;
        public string ActorName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? EntityType { get; set; }
        public string? EntityId { get; set; }
        public int? ProjectId { get; set; }
        public string Summary { get; set; } = string.Empty;
    }
}
