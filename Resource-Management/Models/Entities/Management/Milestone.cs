using System;
using System.Collections.Generic;
using Resource_Management.Models.Enums;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class Milestone
    {
        public int MilestoneId { get; set; }
        public int ProjectId { get; set; }
        public string MilestoneName { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public DateTime? DueDate { get; set; }
        public MilestoneStatus Status { get; set; } = MilestoneStatus.NotStarted;
        public byte Progress { get; set; } = 0;
        public int? LinkedScope { get; set; }
        public int OrderIndex { get; set; } = 0;
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Project? Project { get; set; }
        public ScopeItem? ScopeItem { get; set; }
        public User? Creator { get; set; }

        public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
