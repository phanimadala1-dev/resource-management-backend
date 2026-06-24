using System;
using System.Collections.Generic;
using Resource_Management.Models.Enums;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public int? MilestoneId { get; set; }
        public decimal Amount { get; set; } = 0.00m;
        public DateTime? RaisedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
        public string? Notes { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Project? Project { get; set; }
        public Milestone? Milestone { get; set; }
        public User? Creator { get; set; }

        public ICollection<Receivable> Receivables { get; set; } = new List<Receivable>();
    }
}
