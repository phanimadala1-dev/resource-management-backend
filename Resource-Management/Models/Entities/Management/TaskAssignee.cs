using System;
using Resource_Management.Models.Enums;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class TaskAssignee
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public ProjectTaskStatus IndStatus { get; set; } = ProjectTaskStatus.NotStarted;

        // Navigation
        public ProjectTask? Task { get; set; }
        public User? User { get; set; }
    }
}
