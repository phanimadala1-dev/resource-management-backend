using System;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.EmployeeSpace
{
    public class EsRecognition
    {
        public int RecId { get; set; }
        public int EmployeeId { get; set; }
        public int? GivenBy { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? Employee { get; set; }
        public User? Giver { get; set; }
    }

}
