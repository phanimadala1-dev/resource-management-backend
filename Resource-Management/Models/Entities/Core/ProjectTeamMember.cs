using System;
using Resource_Management.Models.Enums;

namespace Resource_Management.Models.Entities.Core
{
    public class ProjectTeamMember
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public string? Role { get; set; }
        public UserStatus EmpStatus { get; set; } = UserStatus.FullTime;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Project? Project { get; set; }
        public User? User { get; set; }
    }
}
