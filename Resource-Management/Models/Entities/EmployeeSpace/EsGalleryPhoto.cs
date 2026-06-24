using System;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Models.Entities.EmployeeSpace
{
    public class EsGalleryPhoto
    {
        public int Id { get; set; }
        public int AlbumId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? Caption { get; set; }
        public int? UploadedBy { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public EsGalleryAlbum? Album { get; set; }
        public User? Uploader { get; set; }
    }

}
