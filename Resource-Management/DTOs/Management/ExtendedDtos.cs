using System;
using System.Collections.Generic;

namespace Resource_Management.DTOs.Management
{
    public class ProjectCustomerInfoDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string? ContactName { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? Organization { get; set; }
        public string? Address { get; set; }
        public string? Notes { get; set; }
        public decimal? ContractValue { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ProjectCustomerInfoCreateDto
    {
        public int ProjectId { get; set; }
        public string? ContactName { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? Organization { get; set; }
        public string? Address { get; set; }
        public string? Notes { get; set; }
        public decimal? ContractValue { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class NotificationDto
    {
        public int NotifId { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Body { get; set; }
        public string? Type { get; set; }
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class NotificationCreateDto
    {
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Body { get; set; }
        public string? Type { get; set; }
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
    }

    public class PasswordResetRequestDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserCode { get; set; }
        public string? UserName { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Reason { get; set; }
        public DateTime RequestedAt { get; set; }
        public int? ResolvedBy { get; set; }
        public string? ResolverName { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }

    public class PasswordResetRequestCreateDto
    {
        public string UserCode { get; set; } = string.Empty;
        public string? Reason { get; set; }
    }

    public class PasswordResetActionDto
    {
        public string Status { get; set; } = "Resolved";
        public string? NewPassword { get; set; }
    }

    public class EsPostDto
    {
        public int PostId { get; set; }
        public int AuthorId { get; set; }
        public string? AuthorCode { get; set; }
        public string? AuthorName { get; set; }
        public string PostType { get; set; } = "general";
        public string? TextContent { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsPinned { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Dictionary<string, int> Reactions { get; set; } = new();
    }

    public class EsPostCreateDto
    {
        public int? PostId { get; set; }
        public string PostType { get; set; } = "general";
        public string? TextContent { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsPinned { get; set; }
    }

    public class EsRecognitionDto
    {
        public int RecId { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public int? GivenBy { get; set; }
        public string? GiverName { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class EsRecognitionCreateDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class EsGalleryAlbumDto
    {
        public int AlbumId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? CoverEmoji { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatorName { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<EsGalleryPhotoDto> Photos { get; set; } = new();
    }

    public class EsGalleryPhotoDto
    {
        public int Id { get; set; }
        public int AlbumId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? Caption { get; set; }
        public int? UploadedBy { get; set; }
        public string? UploaderName { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    public class EsGalleryAlbumCreateDto
    {
        public int? AlbumId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? CoverEmoji { get; set; }
    }

    public class EsGalleryPhotoCreateDto
    {
        public int AlbumId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? Caption { get; set; }
    }

    public class EmployeeSpaceFeedDto
    {
        public List<EsPostDto> Posts { get; set; } = new();
        public List<EsRecognitionDto> Recognitions { get; set; } = new();
        public List<EsGalleryAlbumDto> Gallery { get; set; } = new();
    }
}
