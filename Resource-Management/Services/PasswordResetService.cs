using System;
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
    public class PasswordResetService : IPasswordResetService
    {
        private readonly AppDbContext _context;

        public PasswordResetService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PasswordResetRequestDto>> GetPendingAsync()
        {
            return await _context.PasswordResetRequests
                .Where(r => r.Status == "Pending")
                .Include(r => r.User)
                .Include(r => r.Resolver)
                .OrderByDescending(r => r.RequestedAt)
                .Select(r => new PasswordResetRequestDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    UserCode = r.User != null ? r.User.UserCode : null,
                    UserName = r.User != null ? r.User.Name : null,
                    Status = r.Status,
                    Reason = r.Reason,
                    RequestedAt = r.RequestedAt,
                    ResolvedBy = r.ResolvedBy,
                    ResolverName = r.Resolver != null ? r.Resolver.Name : null,
                    ResolvedAt = r.ResolvedAt
                })
                .ToListAsync();
        }

        public async Task<PasswordResetRequestDto> SubmitRequestAsync(PasswordResetRequestCreateDto request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserCode == request.UserCode);
            if (user == null) throw new InvalidOperationException("User not found");

            var existing = await _context.PasswordResetRequests
                .FirstOrDefaultAsync(r => r.UserId == user.UserId && r.Status == "Pending");
            if (existing != null)
            {
                return new PasswordResetRequestDto
                {
                    Id = existing.Id,
                    UserId = existing.UserId,
                    UserCode = user.UserCode,
                    UserName = user.Name,
                    Status = existing.Status,
                    Reason = existing.Reason,
                    RequestedAt = existing.RequestedAt
                };
            }

            var resetReq = new PasswordResetRequest
            {
                UserId = user.UserId,
                Status = "Pending",
                Reason = request.Reason,
                RequestedAt = DateTime.UtcNow
            };
            _context.PasswordResetRequests.Add(resetReq);
            await _context.SaveChangesAsync();

            return new PasswordResetRequestDto
            {
                Id = resetReq.Id,
                UserId = user.UserId,
                UserCode = user.UserCode,
                UserName = user.Name,
                Status = resetReq.Status,
                Reason = resetReq.Reason,
                RequestedAt = resetReq.RequestedAt
            };
        }

        public async Task<bool> ResolveRequestAsync(int requestId, PasswordResetActionDto action, int resolverId)
        {
            var req = await _context.PasswordResetRequests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == requestId);
            if (req == null) return false;

            req.Status = action.Status;
            req.ResolvedBy = resolverId;
            req.ResolvedAt = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(action.NewPassword) && req.User != null)
            {
                req.User.Password = action.NewPassword;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
