using System;
using Resource_Management.Models.Enums;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class ActionPoint
    {
        public int ActionId { get; set; }
        public int ProjectId { get; set; }
        public int? ScopeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? AssignedTo { get; set; }
        public ActionPriority? Priority { get; set; }
        public ActionStatus Status { get; set; } = ActionStatus.Open;
        public DateTime? DueDate { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Project? Project { get; set; }
        public ScopeItem? ScopeItem { get; set; }
        public User? AssignedUser { get; set; }
        public User? Creator { get; set; }
    }
}
