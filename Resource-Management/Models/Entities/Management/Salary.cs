using System;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class Salary
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string MonthYear { get; set; } = string.Empty; // 'YYYY-MM'
        public int? ProjectId { get; set; }
        public decimal Basic { get; set; } = 0.00m;
        public decimal Allowances { get; set; } = 0.00m;
        public decimal Deductions { get; set; } = 0.00m;
        public decimal NetSalary { get; set; } = 0.00m;
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public User? User { get; set; }
        public Project? Project { get; set; }
    }
}
