using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Resource_Management.Data;
using Resource_Management.DTOs.Management;
using Resource_Management.Interfaces;
using Resource_Management.Models.Entities.EmployeeSpace;

namespace Resource_Management.Services
{
    public class EmployeeSpaceService : IEmployeeSpaceService
    {
        private readonly AppDbContext _context;

        public EmployeeSpaceService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeSpaceFeedDto> GetFeedAsync()
        {
            var posts = await _context.EsPosts
                .Include(p => p.Author)
                .OrderByDescending(p => p.IsPinned)
                .ThenByDescending(p => p.CreatedAt)
                .ToListAsync();

            var postIds = posts.Select(p => p.PostId).ToList();
            var reactions = await _context.EsPostReactions
                .Where(r => postIds.Contains(r.PostId))
                .ToListAsync();

            var recognitions = await _context.EsRecognitions
                .Include(r => r.Employee)
                .Include(r => r.Giver)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var albums = await _context.EsGalleryAlbums
                .Include(a => a.Photos)
                .ThenInclude(ph => ph.Uploader)
                .Include(a => a.Creator)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return new EmployeeSpaceFeedDto
            {
                Posts = posts.Select(p => MapPost(p, reactions.Where(r => r.PostId == p.PostId))).ToList(),
                Recognitions = recognitions.Select(MapRecognition).ToList(),
                Gallery = albums.Select(MapAlbum).ToList()
            };
        }

        public async Task<EsPostDto> SavePostAsync(EsPostCreateDto request, int authorId)
        {
            EsPost post;
            if (request.PostId.HasValue && request.PostId.Value > 0)
            {
                post = await _context.EsPosts.FindAsync(request.PostId.Value)
                    ?? throw new InvalidOperationException("Post not found");
                post.PostType = request.PostType;
                post.TextContent = request.TextContent;
                post.ImageUrl = request.ImageUrl;
                post.IsPinned = request.IsPinned;
                post.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                post = new EsPost
                {
                    AuthorId = authorId,
                    PostType = request.PostType,
                    TextContent = request.TextContent,
                    ImageUrl = request.ImageUrl,
                    IsPinned = request.IsPinned,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.EsPosts.Add(post);
            }

            await _context.SaveChangesAsync();
            await _context.Entry(post).Reference(p => p.Author).LoadAsync();
            return MapPost(post, Enumerable.Empty<EsPostReaction>());
        }

        public async Task<bool> DeletePostAsync(int postId)
        {
            var post = await _context.EsPosts.FindAsync(postId);
            if (post == null) return false;
            var reactions = _context.EsPostReactions.Where(r => r.PostId == postId);
            _context.EsPostReactions.RemoveRange(reactions);
            _context.EsPosts.Remove(post);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleReactionAsync(int postId, int userId, string reaction)
        {
            var existing = await _context.EsPostReactions
                .FirstOrDefaultAsync(r => r.PostId == postId && r.UserId == userId);
            if (existing != null)
            {
                _context.EsPostReactions.Remove(existing);
            }
            else
            {
                _context.EsPostReactions.Add(new EsPostReaction
                {
                    PostId = postId,
                    UserId = userId,
                    Reaction = reaction,
                    ReactedAt = DateTime.UtcNow
                });
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<EsRecognitionDto> SaveRecognitionAsync(EsRecognitionCreateDto request, int giverId)
        {
            var employee = await _context.Users.FirstOrDefaultAsync(u => u.UserCode == request.EmployeeCode);
            if (employee == null) throw new InvalidOperationException("Employee not found");

            var rec = new EsRecognition
            {
                EmployeeId = employee.UserId,
                GivenBy = giverId,
                Category = request.Category,
                Message = request.Message,
                CreatedAt = DateTime.UtcNow
            };
            _context.EsRecognitions.Add(rec);
            await _context.SaveChangesAsync();
            await _context.Entry(rec).Reference(r => r.Employee).LoadAsync();
            await _context.Entry(rec).Reference(r => r.Giver).LoadAsync();
            return MapRecognition(rec);
        }

        public async Task<EsGalleryAlbumDto> SaveAlbumAsync(EsGalleryAlbumCreateDto request, int creatorId)
        {
            EsGalleryAlbum album;
            if (request.AlbumId.HasValue && request.AlbumId.Value > 0)
            {
                album = await _context.EsGalleryAlbums.FindAsync(request.AlbumId.Value)
                    ?? throw new InvalidOperationException("Album not found");
                album.Title = request.Title;
                album.Description = request.Description;
                album.CoverEmoji = request.CoverEmoji;
            }
            else
            {
                album = new EsGalleryAlbum
                {
                    Title = request.Title,
                    Description = request.Description,
                    CoverEmoji = request.CoverEmoji ?? "📸",
                    CreatedBy = creatorId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.EsGalleryAlbums.Add(album);
            }

            await _context.SaveChangesAsync();
            await _context.Entry(album).Reference(a => a.Creator).LoadAsync();
            return MapAlbum(album);
        }

        public async Task<EsGalleryPhotoDto> AddPhotoAsync(EsGalleryPhotoCreateDto request, int uploaderId)
        {
            var photo = new EsGalleryPhoto
            {
                AlbumId = request.AlbumId,
                ImageUrl = request.ImageUrl,
                Caption = request.Caption,
                UploadedBy = uploaderId,
                UploadedAt = DateTime.UtcNow
            };
            _context.EsGalleryPhotos.Add(photo);
            await _context.SaveChangesAsync();
            await _context.Entry(photo).Reference(p => p.Uploader).LoadAsync();
            return new EsGalleryPhotoDto
            {
                Id = photo.Id,
                AlbumId = photo.AlbumId,
                ImageUrl = photo.ImageUrl,
                Caption = photo.Caption,
                UploadedBy = photo.UploadedBy,
                UploaderName = photo.Uploader?.Name,
                UploadedAt = photo.UploadedAt
            };
        }

        public async Task<bool> DeleteAlbumAsync(int albumId)
        {
            var album = await _context.EsGalleryAlbums.Include(a => a.Photos).FirstOrDefaultAsync(a => a.AlbumId == albumId);
            if (album == null) return false;
            _context.EsGalleryPhotos.RemoveRange(album.Photos);
            _context.EsGalleryAlbums.Remove(album);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePhotoAsync(int photoId)
        {
            var photo = await _context.EsGalleryPhotos.FindAsync(photoId);
            if (photo == null) return false;
            _context.EsGalleryPhotos.Remove(photo);
            await _context.SaveChangesAsync();
            return true;
        }

        private static EsPostDto MapPost(EsPost p, IEnumerable<EsPostReaction> reactions)
        {
            return new EsPostDto
            {
                PostId = p.PostId,
                AuthorId = p.AuthorId,
                AuthorCode = p.Author?.UserCode,
                AuthorName = p.Author?.Name,
                PostType = p.PostType,
                TextContent = p.TextContent,
                ImageUrl = p.ImageUrl,
                IsPinned = p.IsPinned,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                Reactions = reactions.GroupBy(r => r.Reaction).ToDictionary(g => g.Key, g => g.Count())
            };
        }

        private static EsRecognitionDto MapRecognition(EsRecognition r) => new()
        {
            RecId = r.RecId,
            EmployeeId = r.EmployeeId,
            EmployeeCode = r.Employee?.UserCode,
            EmployeeName = r.Employee?.Name,
            GivenBy = r.GivenBy,
            GiverName = r.Giver?.Name,
            Category = r.Category,
            Message = r.Message,
            CreatedAt = r.CreatedAt
        };

        private static EsGalleryAlbumDto MapAlbum(EsGalleryAlbum a) => new()
        {
            AlbumId = a.AlbumId,
            Title = a.Title,
            Description = a.Description,
            CoverEmoji = a.CoverEmoji,
            CreatedBy = a.CreatedBy,
            CreatorName = a.Creator?.Name,
            CreatedAt = a.CreatedAt,
            Photos = a.Photos.Select(ph => new EsGalleryPhotoDto
            {
                Id = ph.Id,
                AlbumId = ph.AlbumId,
                ImageUrl = ph.ImageUrl,
                Caption = ph.Caption,
                UploadedBy = ph.UploadedBy,
                UploaderName = ph.Uploader?.Name,
                UploadedAt = ph.UploadedAt
            }).ToList()
        };
    }
}
