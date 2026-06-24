using System;
using Resource_Management.Models.Enums;

namespace Resource_Management.DTOs.Core
{
    public class BranchDto
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
    }

    public class RoleDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
    }

    public class UserDto
    {
        public int UserId { get; set; }
        public string? UserCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int? BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? Location { get; set; }
        public string? Birthday { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePicUrl { get; set; }
        public int? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public UserStatus Status { get; set; }
        public bool IsActive { get; set; }
    }

    public class UserCreateDto
    {
        public int? UserId { get; set; } // Set if updating
        public string? UserCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string Password { get; set; } = string.Empty;
        public int RoleId { get; set; } = 3;
        public int? BranchId { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? Location { get; set; }
        public string? Birthday { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePicUrl { get; set; }
        public UserStatus Status { get; set; } = UserStatus.FullTime;
        public bool? IsActive { get; set; } = true; // Set if updating
        public int? ProjectId { get; set; } // Set if updating primary project
    }

    public class UserUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Password { get; set; } // If updated
        public int RoleId { get; set; }
        public int? BranchId { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? Location { get; set; }
        public string? Birthday { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePicUrl { get; set; }
        public int? ProjectId { get; set; }
        public UserStatus Status { get; set; }
        public bool IsActive { get; set; }
    }

    public class ProjectDto
    {
        public int ProjectId { get; set; }
        public string? ProjectCode { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? Icon { get; set; }
        public ProjectStatus Status { get; set; }
        public string? ProjectType { get; set; }
        public string? TechStack { get; set; }
        public string? ClientName { get; set; }
        public string? ProjectManager { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? TargetGoLive { get; set; }
        public string? Description { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatorName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ProjectCreateDto
    {
        public int? ProjectId { get; set; } // Set if updating
        public string? ProjectCode { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public string? Icon { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.Active;
        public string? ProjectType { get; set; }
        public string? TechStack { get; set; }
        public string? ClientName { get; set; }
        public string? ProjectManager { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? TargetGoLive { get; set; }
        public string? Description { get; set; }
    }
}
