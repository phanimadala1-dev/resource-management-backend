using System.Collections.Generic;
using System.Threading.Tasks;
using Resource_Management.DTOs.Core;

namespace Resource_Management.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<UserDto> CreateUserAsync(UserCreateDto request);
        Task<bool> UpdateUserAsync(int id, UserUpdateDto request);
        Task<bool> DeleteUserAsync(int id);
        Task<IEnumerable<RoleDto>> GetRolesAsync();
        Task<IEnumerable<BranchDto>> GetBranchesAsync();
        Task<bool> ChangePasswordAsync(int id, string newPassword);
    }
}
