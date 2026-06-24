using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Resource_Management.Data;
using Resource_Management.DTOs.Core;
using Resource_Management.Interfaces;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Branch)
                .Include(u => u.PrimaryProject)
                .ToListAsync();

            return users.Select(u => MapToDto(u));
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Branch)
                .Include(u => u.PrimaryProject)
                .FirstOrDefaultAsync(u => u.UserId == id);

            return user == null ? null : MapToDto(user);
        }

        public async Task<UserDto> CreateUserAsync(UserCreateDto request)
        {
            var user = new User
            {
                UserCode = request.UserCode,
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                Password = request.Password,
                RoleId = request.RoleId,
                BranchId = request.BranchId,
                Department = request.Department,
                Designation = request.Designation,
                Location = request.Location,
                Birthday = request.Birthday,
                JoiningDate = request.JoiningDate,
                Bio = request.Bio,
                ProfilePicUrl = request.ProfilePicUrl,
                Status = request.Status,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Fetch relations
            var createdUser = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Branch)
                .Include(u => u.PrimaryProject)
                .FirstAsync(u => u.UserId == user.UserId);

            return MapToDto(createdUser);
        }

        public async Task<bool> UpdateUserAsync(int id, UserUpdateDto request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            user.Name = request.Name;
            user.Phone = request.Phone;
            user.RoleId = request.RoleId;
            user.BranchId = request.BranchId;
            user.Department = request.Department;
            user.Designation = request.Designation;
            user.Location = request.Location;
            user.Birthday = request.Birthday;
            user.Bio = request.Bio;
            user.ProfilePicUrl = request.ProfilePicUrl;
            user.ProjectId = request.ProjectId;
            user.Status = request.Status;
            user.IsActive = request.IsActive;
            user.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                user.Password = request.Password;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<RoleDto>> GetRolesAsync()
        {
            return await _context.Roles
                .Select(r => new RoleDto
                {
                    RoleId = r.RoleId,
                    RoleName = r.RoleName,
                    DisplayName = r.DisplayName
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<BranchDto>> GetBranchesAsync()
        {
            return await _context.Branches
                .Select(b => new BranchDto
                {
                    BranchId = b.BranchId,
                    BranchName = b.BranchName
                })
                .ToListAsync();
        }

        public async Task<bool> ChangePasswordAsync(int id, string newPassword)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            user.Password = newPassword;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        private static UserDto MapToDto(User u)
        {
            return new UserDto
            {
                UserId = u.UserId,
                UserCode = u.UserCode,
                Name = u.Name,
                Email = u.Email,
                Phone = u.Phone,
                RoleId = u.RoleId,
                RoleName = u.Role?.RoleName ?? string.Empty,
                BranchId = u.BranchId,
                BranchName = u.Branch?.BranchName,
                Department = u.Department,
                Designation = u.Designation,
                Location = u.Location,
                Birthday = u.Birthday,
                JoiningDate = u.JoiningDate,
                Bio = u.Bio,
                ProfilePicUrl = u.ProfilePicUrl,
                ProjectId = u.ProjectId,
                ProjectName = u.PrimaryProject?.ProjectName,
                Status = u.Status,
                IsActive = u.IsActive
            };
        }
    }
}
