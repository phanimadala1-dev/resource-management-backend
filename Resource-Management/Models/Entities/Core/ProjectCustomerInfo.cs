using System;

namespace Resource_Management.Models.Entities.Core
{
    public class ProjectCustomerInfo
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string? ContactName { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? Organization { get; set; }
        public string? Address { get; set; }
        public string? Notes { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Project? Project { get; set; }
    }
}
