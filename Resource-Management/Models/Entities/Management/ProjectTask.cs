using System;
using System.Collections.Generic;
using Resource_Management.Models.Enums;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class ProjectTask
    {
        public int TaskId { get; set; }
        public int ProjectId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.NotStarted;
        public TaskPriority? Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public TaskStage? Stage { get; set; }
        public string? Department { get; set; }
        public string? RaisedBy { get; set; }
        public string? Responsible { get; set; }
        public byte Progress { get; set; } = 0;
        public int? ScopeId { get; set; }
        public int? MilestoneId { get; set; }
        public string? Remarks { get; set; }
        public string? Attachments { get; set; }
        public string? Comments { get; set; }
        public string? Location { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Project? Project { get; set; }
        public ScopeItem? ScopeItem { get; set; }
        public Milestone? Milestone { get; set; }
        public User? Creator { get; set; }

        public ICollection<TaskAssignee> Assignees { get; set; } = new List<TaskAssignee>();
    }
}
