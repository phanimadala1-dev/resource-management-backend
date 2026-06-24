using System;
using System.Collections.Generic;
using Resource_Management.Models.Enums;
using Resource_Management.Models.Entities.Management;
using Resource_Management.Models.Entities.System;

namespace Resource_Management.Models.Entities.Core
{
    public class User
    {
        public int UserId { get; set; }
        public string? UserCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string Password { get; set; } = string.Empty;
        public int RoleId { get; set; } = 3; // default: employee
        public int? BranchId { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? Location { get; set; }
        public string? Birthday { get; set; } // MM-DD
        public DateTime? JoiningDate { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePicUrl { get; set; }
        public int? ProjectId { get; set; }
        public UserStatus Status { get; set; } = UserStatus.FullTime;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Role? Role { get; set; }
        public Branch? Branch { get; set; }
        public Project? PrimaryProject { get; set; } // Map to users.project_id

        // Many-to-many relationship mapping through UserAssignedProject
        public ICollection<UserAssignedProject> AssignedProjects { get; set; } = new List<UserAssignedProject>();
        
        // Memberships in projects as team members
        public ICollection<ProjectTeamMember> TeamMemberships { get; set; } = new List<ProjectTeamMember>();

        // Tasks assigned
        public ICollection<TaskAssignee> TaskAssignees { get; set; } = new List<TaskAssignee>();

        // Creator references
        public ICollection<Project> CreatedProjects { get; set; } = new List<Project>();
        public ICollection<ScopeItem> CreatedScopes { get; set; } = new List<ScopeItem>();
        public ICollection<Milestone> CreatedMilestones { get; set; } = new List<Milestone>();
        public ICollection<ActionPoint> CreatedActionPoints { get; set; } = new List<ActionPoint>();
        public ICollection<ActionPoint> AssignedActionPoints { get; set; } = new List<ActionPoint>();
        public ICollection<ProjectTask> CreatedTasks { get; set; } = new List<ProjectTask>();
        public ICollection<Invoice> CreatedInvoices { get; set; } = new List<Invoice>();
        public ICollection<Salary> Salaries { get; set; } = new List<Salary>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
        public ICollection<Leave> ApprovedLeaves { get; set; } = new List<Leave>();
        public ICollection<Report> Reports { get; set; } = new List<Report>();
        public ICollection<Announcement> AnnouncementsPosted { get; set; } = new List<Announcement>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
