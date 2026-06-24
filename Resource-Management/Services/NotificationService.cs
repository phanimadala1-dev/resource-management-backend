using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Resource_Management.Data;
using Resource_Management.DTOs.Management;
using Resource_Management.Interfaces;
using Resource_Management.Models.Entities.System;

namespace Resource_Management.Services
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _context;

        public NotificationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(int userId, bool? unreadOnly = null)
        {
            var query = _context.Notifications
                .Where(n => n.UserId == userId)
                .Include(n => n.User)
                .AsQueryable();

            if (unreadOnly == true)
                query = query.Where(n => !n.IsRead);

            return await query
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    NotifId = n.NotifId,
                    UserId = n.UserId,
                    UserName = n.User != null ? n.User.Name : null,
                    Title = n.Title,
                    Body = n.Body,
                    Type = n.Type,
                    EntityType = n.EntityType,
                    EntityId = n.EntityId,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<NotificationDto> CreateAsync(NotificationCreateDto request)
        {
            var notif = new Notification
            {
                UserId = request.UserId,
                Title = request.Title,
                Body = request.Body,
                Type = request.Type,
                EntityType = request.EntityType,
                EntityId = request.EntityId,
                IsRead = false,
                CreatedAt = System.DateTime.UtcNow
            };
            _context.Notifications.Add(notif);
            await _context.SaveChangesAsync();
            return new NotificationDto
            {
                NotifId = notif.NotifId,
                UserId = notif.UserId,
                Title = notif.Title,
                Body = notif.Body,
                Type = notif.Type,
                EntityType = notif.EntityType,
                EntityId = notif.EntityId,
                IsRead = notif.IsRead,
                CreatedAt = notif.CreatedAt
            };
        }

        public async Task<bool> MarkReadAsync(int notifId, int userId)
        {
            var notif = await _context.Notifications.FirstOrDefaultAsync(n => n.NotifId == notifId && n.UserId == userId);
            if (notif == null) return false;
            notif.IsRead = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkAllReadAsync(int userId)
        {
            var notifs = await _context.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
            foreach (var n in notifs) n.IsRead = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
