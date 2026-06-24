using System;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class AuditLog
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
        public string? OldValue { get; set; } // JSON content
        public string? NewValue { get; set; } // JSON content
        public string? IpAddress { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
    }
}
