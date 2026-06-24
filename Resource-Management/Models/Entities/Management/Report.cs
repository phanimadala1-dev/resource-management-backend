using System;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class Report
    {
        public int ReportId { get; set; }
        public int ProjectId { get; set; }
        public int? UserId { get; set; }
        public DateTime ReportDate { get; set; }
        public string? Department { get; set; }
        public string UpdateText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Project? Project { get; set; }
        public User? User { get; set; }
    }
}
