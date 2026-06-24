using System;
using System.Collections.Generic;
using Resource_Management.Models.Enums;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class ScopeItem
    {
        public int ScopeId { get; set; }
        public int ProjectId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
        public byte Progress { get; set; } = 0;
        public ScopeStatus Status { get; set; } = ScopeStatus.NotStarted;
        public int OrderIndex { get; set; } = 0;
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Project? Project { get; set; }
        public User? Creator { get; set; }

        public ICollection<ScopeSubPoint> SubPoints { get; set; } = new List<ScopeSubPoint>();
        public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
        public ICollection<ActionPoint> ActionPoints { get; set; } = new List<ActionPoint>();
        public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}
