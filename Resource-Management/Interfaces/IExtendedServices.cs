using System.Collections.Generic;
using System.Threading.Tasks;
using Resource_Management.DTOs.Management;

namespace Resource_Management.Interfaces
{
    public interface IEmployeeSpaceService
    {
        Task<EmployeeSpaceFeedDto> GetFeedAsync();
        Task<EsPostDto> SavePostAsync(EsPostCreateDto request, int authorId);
        Task<bool> DeletePostAsync(int postId);
        Task<bool> ToggleReactionAsync(int postId, int userId, string reaction);
        Task<EsRecognitionDto> SaveRecognitionAsync(EsRecognitionCreateDto request, int giverId);
        Task<EsGalleryAlbumDto> SaveAlbumAsync(EsGalleryAlbumCreateDto request, int creatorId);
        Task<EsGalleryPhotoDto> AddPhotoAsync(EsGalleryPhotoCreateDto request, int uploaderId);
        Task<bool> DeleteAlbumAsync(int albumId);
        Task<bool> DeletePhotoAsync(int photoId);
    }

    public interface INotificationService
    {
        Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(int userId, bool? unreadOnly = null);
        Task<NotificationDto> CreateAsync(NotificationCreateDto request);
        Task<bool> MarkReadAsync(int notifId, int userId);
        Task<bool> MarkAllReadAsync(int userId);
    }

    public interface IPasswordResetService
    {
        Task<IEnumerable<PasswordResetRequestDto>> GetPendingAsync();
        Task<PasswordResetRequestDto> SubmitRequestAsync(PasswordResetRequestCreateDto request);
        Task<bool> ResolveRequestAsync(int requestId, PasswordResetActionDto action, int resolverId);
    }

}
