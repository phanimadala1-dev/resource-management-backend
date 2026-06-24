using System;
using System.Collections.Generic;

namespace Resource_Management.Models.Entities.Core
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty; // 'admin', 'team_lead', etc.
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
