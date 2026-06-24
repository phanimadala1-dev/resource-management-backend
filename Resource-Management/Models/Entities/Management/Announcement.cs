using System;
using Resource_Management.Models.Enums;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class Announcement
    {
        public int AnnId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public AnnouncementPriority Priority { get; set; } = AnnouncementPriority.Normal;
        public string? TargetRoles { get; set; } // JSON string e.g. ["employee","team_lead"]
        public string? TargetBranches { get; set; } // JSON string e.g. [1,2,3]
        public bool IsPinned { get; set; } = false;
        public int? PostedBy { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? Poster { get; set; }
    }
}
