using System;
using Microsoft.EntityFrameworkCore;
using Resource_Management.Models.Entities.Core;
using Resource_Management.Models.Entities.EmployeeSpace;
using Resource_Management.Models.Entities.Management;
using Resource_Management.Models.Entities.System;
using Resource_Management.Models.Enums;

namespace Resource_Management.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Core DbSets
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectCustomerInfo> ProjectCustomerInfos { get; set; }
        public DbSet<ProjectTeamMember> ProjectTeamMembers { get; set; }
        public DbSet<UserAssignedProject> UserAssignedProjects { get; set; }

        // Management DbSets
        public DbSet<ScopeItem> ScopeItems { get; set; }
        public DbSet<ScopeSubPoint> ScopeSubPoints { get; set; }
        public DbSet<Milestone> Milestones { get; set; }
        public DbSet<ActionPoint> ActionPoints { get; set; }
        public DbSet<ProjectTask> Tasks { get; set; }
        public DbSet<TaskAssignee> TaskAssignees { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Receivable> Receivables { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        // System DbSets
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<LoginAttempt> LoginAttempts { get; set; }
        public DbSet<PasswordResetRequest> PasswordResetRequests { get; set; }

        // Employee Space DbSets
        public DbSet<EsPost> EsPosts { get; set; }
        public DbSet<EsRecognition> EsRecognitions { get; set; }
        public DbSet<EsGalleryAlbum> EsGalleryAlbums { get; set; }
        public DbSet<EsGalleryPhoto> EsGalleryPhotos { get; set; }
        public DbSet<EsPostReaction> EsPostReactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================================
            // 1. Table Names Mappings
            // ============================================================
            modelBuilder.Entity<Branch>().ToTable("branches");
            modelBuilder.Entity<Role>().ToTable("roles");
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Project>().ToTable("projects");
            modelBuilder.Entity<ProjectCustomerInfo>().ToTable("project_customer_info");
            modelBuilder.Entity<ProjectTeamMember>().ToTable("project_team_members");
            modelBuilder.Entity<UserAssignedProject>().ToTable("user_assigned_projects");

            modelBuilder.Entity<ScopeItem>().ToTable("scope_items");
            modelBuilder.Entity<ScopeSubPoint>().ToTable("scope_sub_points");
            modelBuilder.Entity<Milestone>().ToTable("milestones");
            modelBuilder.Entity<ActionPoint>().ToTable("action_points");
            modelBuilder.Entity<ProjectTask>().ToTable("tasks");
            modelBuilder.Entity<TaskAssignee>().ToTable("task_assignees");
            modelBuilder.Entity<Invoice>().ToTable("invoices");
            modelBuilder.Entity<Receivable>().ToTable("receivables");
            modelBuilder.Entity<Salary>().ToTable("salaries");
            modelBuilder.Entity<Attendance>().ToTable("attendance");
            modelBuilder.Entity<Leave>().ToTable("leaves");
            modelBuilder.Entity<Report>().ToTable("reports");
            modelBuilder.Entity<Announcement>().ToTable("announcements");
            modelBuilder.Entity<AuditLog>().ToTable("audit_log");

            modelBuilder.Entity<Notification>().ToTable("notifications");
            modelBuilder.Entity<LoginAttempt>().ToTable("login_attempts");
            modelBuilder.Entity<PasswordResetRequest>().ToTable("password_reset_requests");

            modelBuilder.Entity<EsPost>().ToTable("es_posts");
            modelBuilder.Entity<EsRecognition>().ToTable("es_recognitions");
            modelBuilder.Entity<EsGalleryAlbum>().ToTable("es_gallery_albums");
            modelBuilder.Entity<EsGalleryPhoto>().ToTable("es_gallery_photos");
            modelBuilder.Entity<EsPostReaction>().ToTable("es_post_reactions");

            // ============================================================
            // 1b. Primary Key Mappings for Custom ID Names
            // ============================================================
            modelBuilder.Entity<ScopeItem>().HasKey(s => s.ScopeId);
            modelBuilder.Entity<ActionPoint>().HasKey(ap => ap.ActionId);
            modelBuilder.Entity<ProjectTask>().HasKey(t => t.TaskId);
            modelBuilder.Entity<Announcement>().HasKey(a => a.AnnId);
            modelBuilder.Entity<Notification>().HasKey(n => n.NotifId);
            modelBuilder.Entity<EsPost>().HasKey(p => p.PostId);
            modelBuilder.Entity<EsRecognition>().HasKey(r => r.RecId);
            modelBuilder.Entity<EsGalleryAlbum>().HasKey(a => a.AlbumId);

            // ============================================================
            // 2. Custom Enum Conversions to Match MySQL Schema String values
            // ============================================================
            modelBuilder.Entity<User>()
                .Property(u => u.Status)
                .HasConversion(
                    v => v == UserStatus.FullTime ? "Full Time" :
                         v == UserStatus.PartTime ? "Part Time" :
                         v == UserStatus.Contractor ? "Contractor" : "Consultant",
                    v => v == "Full Time" ? UserStatus.FullTime :
                         v == "Part Time" ? UserStatus.PartTime :
                         v == "Contractor" ? UserStatus.Contractor : UserStatus.Consultant
                );

            modelBuilder.Entity<Project>()
                .Property(p => p.Status)
                .HasConversion(
                    v => v == ProjectStatus.Active ? "Active" :
                         v == ProjectStatus.Planning ? "Planning" :
                         v == ProjectStatus.Onhold ? "On-hold" : "Completed",
                    v => v == "Active" ? ProjectStatus.Active :
                         v == "Planning" ? ProjectStatus.Planning :
                         v == "On-hold" ? ProjectStatus.Onhold : ProjectStatus.Completed
                );

            modelBuilder.Entity<ScopeItem>()
                .Property(s => s.Status)
                .HasConversion(
                    v => v == ScopeStatus.NotStarted ? "Not Started" :
                         v == ScopeStatus.InProgress ? "In Progress" : "Completed",
                    v => v == "Not Started" ? ScopeStatus.NotStarted :
                         v == "In Progress" ? ScopeStatus.InProgress : ScopeStatus.Completed
                );

            modelBuilder.Entity<Milestone>()
                .Property(m => m.Status)
                .HasConversion(
                    v => v == MilestoneStatus.NotStarted ? "Not Started" :
                         v == MilestoneStatus.InProgress ? "In Progress" :
                         v == MilestoneStatus.Completed ? "Completed" : "Delayed",
                    v => v == "Not Started" ? MilestoneStatus.NotStarted :
                         v == "In Progress" ? MilestoneStatus.InProgress :
                         v == "Completed" ? MilestoneStatus.Completed : MilestoneStatus.Delayed
                );

            modelBuilder.Entity<ActionPoint>()
                .Property(ap => ap.Priority)
                .HasConversion(
                    v => v == ActionPriority.HIGH ? "HIGH" :
                         v == ActionPriority.MEDIUM ? "MEDIUM" : "LOW",
                    v => v == "HIGH" ? ActionPriority.HIGH :
                         v == "MEDIUM" ? ActionPriority.MEDIUM : ActionPriority.LOW
                );

            modelBuilder.Entity<ActionPoint>()
                .Property(ap => ap.Status)
                .HasConversion(
                    v => v == ActionStatus.Open ? "Open" :
                         v == ActionStatus.InProgress ? "In Progress" : "Closed",
                    v => v == "Open" ? ActionStatus.Open :
                         v == "In Progress" ? ActionStatus.InProgress : ActionStatus.Closed
                );

            modelBuilder.Entity<ProjectTask>()
                .Property(t => t.Status)
                .HasConversion(
                    v => v == ProjectTaskStatus.NotStarted ? "Not Started" :
                         v == ProjectTaskStatus.Ongoing ? "Ongoing" : "Completed",
                    v => v == "Not Started" ? ProjectTaskStatus.NotStarted :
                         v == "Ongoing" ? ProjectTaskStatus.Ongoing : ProjectTaskStatus.Completed
                );

            modelBuilder.Entity<ProjectTask>()
                .Property(t => t.Priority)
                .HasConversion(
                    v => v == TaskPriority.HIGH ? "HIGH" :
                         v == TaskPriority.MEDIUM ? "MEDIUM" : "",
                    v => v == "HIGH" ? TaskPriority.HIGH :
                         v == "MEDIUM" ? TaskPriority.MEDIUM : TaskPriority.NONE
                );

            modelBuilder.Entity<ProjectTask>()
                .Property(t => t.Stage)
                .HasConversion(
                    v => v == TaskStage.DEVELOPMENT ? "DEVELOPMENT" :
                         v == TaskStage.TESTING ? "TESTING" :
                         v == TaskStage.PRODUCTION ? "PRODUCTION" : "",
                    v => v == "DEVELOPMENT" ? TaskStage.DEVELOPMENT :
                         v == "TESTING" ? TaskStage.TESTING :
                         v == "PRODUCTION" ? TaskStage.PRODUCTION : TaskStage.NONE
                );

            modelBuilder.Entity<TaskAssignee>()
                .Property(ta => ta.IndStatus)
                .HasConversion(
                    v => v == ProjectTaskStatus.NotStarted ? "Not Started" :
                         v == ProjectTaskStatus.Ongoing ? "Ongoing" : "Completed",
                    v => v == "Not Started" ? ProjectTaskStatus.NotStarted :
                         v == "Ongoing" ? ProjectTaskStatus.Ongoing : ProjectTaskStatus.Completed
                );

            modelBuilder.Entity<Invoice>()
                .Property(i => i.Status)
                .HasConversion(
                    v => v == InvoiceStatus.Pending ? "Pending" :
                         v == InvoiceStatus.Paid ? "Paid" :
                         v == InvoiceStatus.Overdue ? "Overdue" : "Partial",
                    v => v == "Pending" ? InvoiceStatus.Pending :
                         v == "Paid" ? InvoiceStatus.Paid :
                         v == "Overdue" ? InvoiceStatus.Overdue : InvoiceStatus.Partial
                );

            modelBuilder.Entity<Receivable>()
                .Property(r => r.Status)
                .HasConversion(
                    v => v == ReceivableStatus.Open ? "Open" :
                         v == ReceivableStatus.Partial ? "Partial" : "Closed",
                    v => v == "Open" ? ReceivableStatus.Open :
                         v == "Partial" ? ReceivableStatus.Partial : ReceivableStatus.Closed
                );

            modelBuilder.Entity<Attendance>()
                .Property(a => a.Status)
                .HasConversion(
                    v => v == AttendanceStatus.Present ? "Present" :
                         v == AttendanceStatus.Absent ? "Absent" :
                         v == AttendanceStatus.HalfDay ? "Half Day" :
                         v == AttendanceStatus.WorkFromHome ? "Work From Home" : "On Leave",
                    v => v == "Present" ? AttendanceStatus.Present :
                         v == "Absent" ? AttendanceStatus.Absent :
                         v == "Half Day" ? AttendanceStatus.HalfDay :
                         v == "Work From Home" ? AttendanceStatus.WorkFromHome : AttendanceStatus.OnLeave
                );

            modelBuilder.Entity<Leave>()
                .Property(l => l.LeaveType)
                .HasConversion(
                    v => v == LeaveType.Casual ? "Casual" :
                         v == LeaveType.Sick ? "Sick" :
                         v == LeaveType.Earned ? "Earned" :
                         v == LeaveType.LossOfPay ? "Loss of Pay" : "Other",
                    v => v == "Casual" ? LeaveType.Casual :
                         v == "Sick" ? LeaveType.Sick :
                         v == "Earned" ? LeaveType.Earned :
                         v == "Loss of Pay" ? LeaveType.LossOfPay : LeaveType.Other
                );

            modelBuilder.Entity<Leave>()
                .Property(l => l.Status)
                .HasConversion(
                    v => v == LeaveStatus.Pending ? "Pending" :
                         v == LeaveStatus.Approved ? "Approved" : "Rejected",
                    v => v == "Pending" ? LeaveStatus.Pending :
                         v == "Approved" ? LeaveStatus.Approved : LeaveStatus.Rejected
                );

            modelBuilder.Entity<Announcement>()
                .Property(a => a.Priority)
                .HasConversion(
                    v => v == AnnouncementPriority.Normal ? "normal" :
                         v == AnnouncementPriority.Important ? "important" : "critical",
                    v => v == "normal" ? AnnouncementPriority.Normal :
                         v == "important" ? AnnouncementPriority.Important : AnnouncementPriority.Critical
                );

            // ============================================================
            // 3. Entity Relationships, Keys and Cascade Rules
            // ============================================================

            // User Assigned Projects (Many-to-Many map)
            modelBuilder.Entity<UserAssignedProject>()
                .HasIndex(uap => new { uap.UserId, uap.ProjectId }).IsUnique();
            modelBuilder.Entity<UserAssignedProject>()
                .HasOne(uap => uap.User)
                .WithMany(u => u.AssignedProjects)
                .HasForeignKey(uap => uap.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserAssignedProject>()
                .HasOne(uap => uap.Project)
                .WithMany(p => p.AssignedUsers)
                .HasForeignKey(uap => uap.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Project Team Member
            modelBuilder.Entity<ProjectTeamMember>()
                .HasIndex(ptm => new { ptm.ProjectId, ptm.UserId }).IsUnique();
            modelBuilder.Entity<ProjectTeamMember>()
                .HasOne(ptm => ptm.Project)
                .WithMany(p => p.TeamMembers)
                .HasForeignKey(ptm => ptm.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ProjectTeamMember>()
                .HasOne(ptm => ptm.User)
                .WithMany(u => u.TeamMemberships)
                .HasForeignKey(ptm => ptm.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Project Customer Info
            modelBuilder.Entity<ProjectCustomerInfo>()
                .HasIndex(pci => pci.ProjectId).IsUnique();
            modelBuilder.Entity<ProjectCustomerInfo>()
                .HasOne(pci => pci.Project)
                .WithOne(p => p.CustomerInfo)
                .HasForeignKey<ProjectCustomerInfo>(pci => pci.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Branch relationship with Project (Cascade Restrict)
            modelBuilder.Entity<Project>()
                .HasOne(p => p.Branch)
                .WithMany(b => b.Projects)
                .HasForeignKey(p => p.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // Project Creator mapping
            modelBuilder.Entity<Project>()
                .HasOne(p => p.Creator)
                .WithMany(u => u.CreatedProjects)
                .HasForeignKey(p => p.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // User mapping to Role
            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserCode).IsUnique();
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // User mapping to Branch
            modelBuilder.Entity<User>()
                .HasOne(u => u.Branch)
                .WithMany(b => b.Users)
                .HasForeignKey(u => u.BranchId)
                .OnDelete(DeleteBehavior.SetNull);

            // User mapping to Primary Project
            modelBuilder.Entity<User>()
                .HasOne(u => u.PrimaryProject)
                .WithMany(p => p.PrimaryAssignedUsers)
                .HasForeignKey(u => u.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);

            // Scope mapping
            modelBuilder.Entity<ScopeItem>()
                .HasOne(s => s.Project)
                .WithMany(p => p.ScopeItems)
                .HasForeignKey(s => s.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ScopeItem>()
                .HasOne(s => s.Creator)
                .WithMany(u => u.CreatedScopes)
                .HasForeignKey(s => s.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // Scope Subpoint mapping
            modelBuilder.Entity<ScopeSubPoint>()
                .HasOne(ssp => ssp.Scope)
                .WithMany(s => s.SubPoints)
                .HasForeignKey(ssp => ssp.ScopeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Milestone mapping
            modelBuilder.Entity<Milestone>()
                .HasOne(m => m.Project)
                .WithMany(p => p.Milestones)
                .HasForeignKey(m => m.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Milestone>()
                .HasOne(m => m.ScopeItem)
                .WithMany(s => s.Milestones)
                .HasForeignKey(m => m.LinkedScope)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Milestone>()
                .HasOne(m => m.Creator)
                .WithMany(u => u.CreatedMilestones)
                .HasForeignKey(m => m.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // ActionPoint mapping
            modelBuilder.Entity<ActionPoint>()
                .HasOne(ap => ap.Project)
                .WithMany(p => p.ActionPoints)
                .HasForeignKey(ap => ap.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ActionPoint>()
                .HasOne(ap => ap.ScopeItem)
                .WithMany(s => s.ActionPoints)
                .HasForeignKey(ap => ap.ScopeId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<ActionPoint>()
                .HasOne(ap => ap.AssignedUser)
                .WithMany(u => u.AssignedActionPoints)
                .HasForeignKey(ap => ap.AssignedTo)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<ActionPoint>()
                .HasOne(ap => ap.Creator)
                .WithMany(u => u.CreatedActionPoints)
                .HasForeignKey(ap => ap.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // Task mapping
            modelBuilder.Entity<ProjectTask>()
                .HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ProjectTask>()
                .HasOne(t => t.ScopeItem)
                .WithMany(s => s.Tasks)
                .HasForeignKey(t => t.ScopeId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<ProjectTask>()
                .HasOne(t => t.Milestone)
                .WithMany(m => m.Tasks)
                .HasForeignKey(t => t.MilestoneId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<ProjectTask>()
                .HasOne(t => t.Creator)
                .WithMany(u => u.CreatedTasks)
                .HasForeignKey(t => t.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // TaskAssignee map
            modelBuilder.Entity<TaskAssignee>()
                .HasIndex(ta => new { ta.TaskId, ta.UserId }).IsUnique();
            modelBuilder.Entity<TaskAssignee>()
                .HasOne(ta => ta.Task)
                .WithMany(t => t.Assignees)
                .HasForeignKey(ta => ta.TaskId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<TaskAssignee>()
                .HasOne(ta => ta.User)
                .WithMany(u => u.TaskAssignees)
                .HasForeignKey(ta => ta.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Invoice mapping
            modelBuilder.Entity<Invoice>()
                .HasIndex(i => i.InvoiceNo).IsUnique();
            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Project)
                .WithMany(p => p.Invoices)
                .HasForeignKey(i => i.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Milestone)
                .WithMany(m => m.Invoices)
                .HasForeignKey(i => i.MilestoneId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Creator)
                .WithMany(u => u.CreatedInvoices)
                .HasForeignKey(i => i.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // Receivable mapping
            modelBuilder.Entity<Receivable>()
                .HasOne(r => r.Invoice)
                .WithMany(i => i.Receivables)
                .HasForeignKey(r => r.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Receivable>()
                .HasOne(r => r.Project)
                .WithMany(p => p.Receivables)
                .HasForeignKey(r => r.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Salary mapping
            modelBuilder.Entity<Salary>()
                .HasIndex(s => new { s.UserId, s.MonthYear }).IsUnique();
            modelBuilder.Entity<Salary>()
                .HasOne(s => s.User)
                .WithMany(u => u.Salaries)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Salary>()
                .HasOne(s => s.Project)
                .WithMany(p => p.Salaries)
                .HasForeignKey(s => s.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);

            // Attendance mapping
            modelBuilder.Entity<Attendance>()
                .HasIndex(a => new { a.UserId, a.AttDate }).IsUnique();
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.User)
                .WithMany(u => u.Attendances)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Leave mapping
            modelBuilder.Entity<Leave>()
                .HasOne(l => l.User)
                .WithMany(u => u.Leaves)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Leave>()
                .HasOne(l => l.Approver)
                .WithMany(u => u.ApprovedLeaves)
                .HasForeignKey(l => l.ApprovedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // Report mapping
            modelBuilder.Entity<Report>()
                .HasOne(r => r.Project)
                .WithMany(p => p.Reports)
                .HasForeignKey(r => r.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Report>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reports)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Announcement mapping
            modelBuilder.Entity<Announcement>()
                .HasOne(a => a.Poster)
                .WithMany(u => u.AnnouncementsPosted)
                .HasForeignKey(a => a.PostedBy)
                .OnDelete(DeleteBehavior.SetNull);

            // Audit Log mapping
            modelBuilder.Entity<AuditLog>()
                .HasOne(al => al.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(al => al.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Notification mapping
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PasswordResetRequest>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<PasswordResetRequest>()
                .HasOne(r => r.Resolver)
                .WithMany()
                .HasForeignKey(r => r.ResolvedBy)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<EsPost>()
                .HasOne(p => p.Author)
                .WithMany()
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<EsRecognition>()
                .HasOne(r => r.Employee)
                .WithMany()
                .HasForeignKey(r => r.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<EsRecognition>()
                .HasOne(r => r.Giver)
                .WithMany()
                .HasForeignKey(r => r.GivenBy)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<EsGalleryAlbum>()
                .HasOne(a => a.Creator)
                .WithMany()
                .HasForeignKey(a => a.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<EsGalleryPhoto>()
                .HasOne(ph => ph.Album)
                .WithMany(a => a.Photos)
                .HasForeignKey(ph => ph.AlbumId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<EsGalleryPhoto>()
                .HasOne(ph => ph.Uploader)
                .WithMany()
                .HasForeignKey(ph => ph.UploadedBy)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<EsPostReaction>()
                .HasIndex(r => new { r.PostId, r.UserId }).IsUnique();
            modelBuilder.Entity<EsPostReaction>()
                .HasOne(r => r.Post)
                .WithMany()
                .HasForeignKey(r => r.PostId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<EsPostReaction>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);


            // ============================================================
            // 5. Global Naming Convention: PascalCase to snake_case Columns
            // ============================================================
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(ConvertToSnakeCase(property.Name));
                }
            }
        }

        private static string ConvertToSnakeCase(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            
            return System.Text.RegularExpressions.Regex.Replace(
                input,
                "([a-z0-9])([A-Z])",
                "$1_$2").ToLower();
        }
    }
}
