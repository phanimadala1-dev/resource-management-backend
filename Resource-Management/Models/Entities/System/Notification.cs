using System;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.System
{
    public class Notification
    {
        public int NotifId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Body { get; set; }
        public string? Type { get; set; }
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
    }
}
