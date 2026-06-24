using System;

namespace Resource_Management.Models.Entities.Core
{
    public class UserAssignedProject
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProjectId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
        public Project? Project { get; set; }
    }
}
