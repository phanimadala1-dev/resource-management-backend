using System;
using System.Collections.Generic;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.EmployeeSpace
{
    public class EsGalleryAlbum
    {
        public int AlbumId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? CoverEmoji { get; set; } = "📸";
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? Creator { get; set; }
        public ICollection<EsGalleryPhoto> Photos { get; set; } = new List<EsGalleryPhoto>();
    }

}
