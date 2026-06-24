using System;
using System.Collections.Generic;
using Resource_Management.Models.Enums;
using Resource_Management.Models.Entities.Management;

namespace Resource_Management.Models.Entities.Core
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string? ProjectCode { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public string? Icon { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.Active;
        public string? ProjectType { get; set; }
        public string? TechStack { get; set; }
        public string? ClientName { get; set; }
        public string? ProjectManager { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? TargetGoLive { get; set; }
        public string? Description { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Branch? Branch { get; set; }
        public User? Creator { get; set; }

        public ProjectCustomerInfo? CustomerInfo { get; set; }
        public ICollection<User> PrimaryAssignedUsers { get; set; } = new List<User>(); // backreference for users.project_id
        public ICollection<UserAssignedProject> AssignedUsers { get; set; } = new List<UserAssignedProject>();
        public ICollection<ProjectTeamMember> TeamMembers { get; set; } = new List<ProjectTeamMember>();
        public ICollection<ScopeItem> ScopeItems { get; set; } = new List<ScopeItem>();
        public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
        public ICollection<ActionPoint> ActionPoints { get; set; } = new List<ActionPoint>();
        public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public ICollection<Receivable> Receivables { get; set; } = new List<Receivable>();
        public ICollection<Salary> Salaries { get; set; } = new List<Salary>();
        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
