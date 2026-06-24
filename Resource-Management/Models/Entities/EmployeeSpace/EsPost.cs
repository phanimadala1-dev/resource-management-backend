using System;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.EmployeeSpace
{
    public class EsPost
    {
        public int PostId { get; set; }
        public int AuthorId { get; set; }
        public string PostType { get; set; } = "general";
        public string? TextContent { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsPinned { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public User? Author { get; set; }
    }

}
