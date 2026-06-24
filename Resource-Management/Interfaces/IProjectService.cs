using System.Collections.Generic;
using System.Threading.Tasks;
using Resource_Management.DTOs.Core;
using Resource_Management.DTOs.Management;

namespace Resource_Management.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectDto>> GetAllProjectsAsync();
        Task<ProjectDto?> GetProjectByIdAsync(int id);
        Task<ProjectDto> CreateProjectAsync(ProjectCreateDto request, int creatorId);
        Task<bool> UpdateProjectAsync(int id, ProjectCreateDto request);
        Task<bool> DeleteProjectAsync(int id);
        Task<bool> AssignUsersToProjectAsync(int projectId, List<int> userIds);
        Task<IEnumerable<UserDto>> GetProjectTeamMembersAsync(int projectId);
        Task<ProjectCustomerInfoDto?> GetCustomerInfoAsync(int projectId);
        Task<ProjectCustomerInfoDto> SaveCustomerInfoAsync(ProjectCustomerInfoCreateDto request);
    }
}
