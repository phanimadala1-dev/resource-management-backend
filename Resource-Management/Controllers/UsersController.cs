using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resource_Management.DTOs.Core;
using Resource_Management.Interfaces;

namespace Resource_Management.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }
            return Ok(user);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] UserCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.UserId.HasValue && request.UserId.Value > 0)
            {
                var updateDto = new UserUpdateDto
                {
                    Name = request.Name,
                    Phone = request.Phone,
                    Password = request.Password,
                    RoleId = request.RoleId,
                    BranchId = request.BranchId,
                    Department = request.Department,
                    Designation = request.Designation,
                    Location = request.Location,
                    Birthday = request.Birthday,
                    Bio = request.Bio,
                    ProfilePicUrl = request.ProfilePicUrl,
                    ProjectId = request.ProjectId,
                    Status = request.Status,
                    IsActive = request.IsActive ?? true
                };

                var success = await _userService.UpdateUserAsync(request.UserId.Value, updateDto);
                if (!success)
                {
                    return NotFound(new { message = "User not found for update" });
                }

                var updatedUser = await _userService.GetUserByIdAsync(request.UserId.Value);
                return Ok(updatedUser);
            }
            else
            {
                var created = await _userService.CreateUserAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = created.UserId }, created);
            }
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _userService.DeleteUserAsync(id);
            if (!success)
            {
                return NotFound(new { message = "User not found" });
            }
            return NoContent();
        }

        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _userService.GetRolesAsync();
            return Ok(roles);
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches()
        {
            var branches = await _userService.GetBranchesAsync();
            return Ok(branches);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest(new { message = "New password cannot be empty" });
            }

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Unauthorized(new { message = "Invalid token claims" });
            }

            var success = await _userService.ChangePasswordAsync(userId, request.NewPassword);
            if (!success)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(new { message = "Password changed successfully" });
        }
    }

    public class ChangePasswordRequest
    {
        public string NewPassword { get; set; } = string.Empty;
    }
}
