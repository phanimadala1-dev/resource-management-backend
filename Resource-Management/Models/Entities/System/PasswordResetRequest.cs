using System;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.System
{
    public class PasswordResetRequest
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Reason { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public int? ResolvedBy { get; set; }
        public DateTime? ResolvedAt { get; set; }

        public User? User { get; set; }
        public User? Resolver { get; set; }
    }

}
