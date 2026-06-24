using System;
using Resource_Management.Models.Enums;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.Management
{
    public class Receivable
    {
        public int ReceivableId { get; set; }
        public int InvoiceId { get; set; }
        public int ProjectId { get; set; }
        public decimal AmountDue { get; set; } = 0.00m;
        public decimal AmountPaid { get; set; } = 0.00m;
        public DateTime? DueDate { get; set; }
        public int DaysOverdue { get; set; } = 0;
        public ReceivableStatus Status { get; set; } = ReceivableStatus.Open;
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Invoice? Invoice { get; set; }
        public Project? Project { get; set; }
    }
}
