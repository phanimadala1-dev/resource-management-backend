using System;

namespace Resource_Management.Models.Entities.Management
{
    public class ScopeSubPoint
    {
        public int Id { get; set; }
        public int ScopeId { get; set; }
        public string SubText { get; set; } = string.Empty;
        public bool IsDone { get; set; } = false;
        public int OrderIndex { get; set; } = 0;

        // Navigation
        public ScopeItem? Scope { get; set; }
    }
}
