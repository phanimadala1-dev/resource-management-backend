using System.Collections.Generic;
using System.Threading.Tasks;
using Resource_Management.DTOs.Management;
using Resource_Management.Models.Enums;

namespace Resource_Management.Interfaces
{
    public interface ITaskService
    {
        // Tasks
        Task<IEnumerable<TaskDto>> GetTasksByProjectAsync(int projectId);
        Task<TaskDto?> GetTaskByIdAsync(int taskId);
        Task<TaskDto> CreateTaskAsync(TaskCreateDto request, int creatorId);
        Task<bool> UpdateTaskAsync(int taskId, TaskCreateDto request);
        Task<bool> UpdateTaskStatusAsync(int taskId, ProjectTaskStatus status, byte progress);
        Task<bool> DeleteTaskAsync(int taskId);

        // Scopes
        Task<IEnumerable<ScopeDto>> GetScopesByProjectAsync(int projectId);
        Task<ScopeDto> CreateScopeAsync(ScopeCreateDto request, int creatorId);
        Task<bool> UpdateScopeAsync(int scopeId, ScopeCreateDto request);
        Task<bool> ToggleSubPointAsync(int subPointId, bool isDone);
        Task<bool> DeleteScopeAsync(int scopeId);

        // Milestones
        Task<IEnumerable<MilestoneDto>> GetMilestonesByProjectAsync(int projectId);
        Task<MilestoneDto> CreateMilestoneAsync(MilestoneCreateDto request, int creatorId);
        Task<bool> UpdateMilestoneAsync(int milestoneId, MilestoneCreateDto request);
        Task<bool> DeleteMilestoneAsync(int milestoneId);

        // Action Points
        Task<IEnumerable<ActionPointDto>> GetActionPointsByProjectAsync(int projectId);
        Task<ActionPointDto> CreateActionPointAsync(ActionPointCreateDto request, int creatorId);
        Task<bool> UpdateActionPointAsync(int actionId, ActionPointCreateDto request);
        Task<bool> UpdateActionPointStatusAsync(int actionId, ActionStatus status);
        Task<bool> DeleteActionPointAsync(int actionId);
    }
}
