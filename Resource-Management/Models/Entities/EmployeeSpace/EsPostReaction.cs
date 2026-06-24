using System;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.EmployeeSpace
{
    public class EsPostReaction
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int UserId { get; set; }
        public string Reaction { get; set; } = "like";
        public DateTime ReactedAt { get; set; } = DateTime.UtcNow;

        public EsPost? Post { get; set; }
        public User? User { get; set; }
    }

}
