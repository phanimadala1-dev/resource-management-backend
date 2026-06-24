using System;

namespace Resource_Management.Models.Entities.System
{
    public class LoginAttempt
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string? Email { get; set; }
        public string? IpAddress { get; set; }
        public bool Success { get; set; } = false;
        public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
    }
}
