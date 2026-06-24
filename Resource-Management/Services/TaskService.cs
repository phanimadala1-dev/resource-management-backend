using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Resource_Management.Data;
using Resource_Management.DTOs.Management;
using Resource_Management.Interfaces;
using Resource_Management.Models.Entities.Management;
using Resource_Management.Models.Enums;

namespace Resource_Management.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // Tasks Operations
        // ============================================================
        public async Task<IEnumerable<TaskDto>> GetTasksByProjectAsync(int projectId)
        {
            var tasks = await _context.Tasks
                .Where(t => t.ProjectId == projectId)
                .Include(t => t.Project)
                .Include(t => t.ScopeItem)
                .Include(t => t.Milestone)
                .Include(t => t.Creator)
                .Include(t => t.Assignees)
                .ThenInclude(ta => ta.User)
                .ToListAsync();

            return tasks.Select(t => MapToTaskDto(t));
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int taskId)
        {
            var t = await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.ScopeItem)
                .Include(t => t.Milestone)
                .Include(t => t.Creator)
                .Include(t => t.Assignees)
                .ThenInclude(ta => ta.User)
                .FirstOrDefaultAsync(task => task.TaskId == taskId);

            return t == null ? null : MapToTaskDto(t);
        }

        public async Task<TaskDto> CreateTaskAsync(TaskCreateDto request, int creatorId)
        {
            var task = new ProjectTask
            {
                ProjectId = request.ProjectId,
                TaskName = request.TaskName,
                Status = request.Status,
                Priority = request.Priority,
                DueDate = request.DueDate,
                Stage = request.Stage,
                Department = request.Department,
                RaisedBy = request.RaisedBy,
                Responsible = request.Responsible,
                Progress = 0,
                ScopeId = request.ScopeId,
                MilestoneId = request.MilestoneId,
                Remarks = request.Remarks,
                Attachments = request.Attachments,
                Comments = request.Comments,
                Location = request.Location,
                CreatedBy = creatorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Add assignees
            if (request.AssigneeUserIds != null && request.AssigneeUserIds.Count > 0)
            {
                foreach (var userId in request.AssigneeUserIds)
                {
                    _context.TaskAssignees.Add(new TaskAssignee
                    {
                        TaskId = task.TaskId,
                        UserId = userId,
                        IndStatus = ProjectTaskStatus.NotStarted
                    });
                }
                await _context.SaveChangesAsync();
            }

            var createdTask = await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.ScopeItem)
                .Include(t => t.Milestone)
                .Include(t => t.Creator)
                .Include(t => t.Assignees)
                .ThenInclude(ta => ta.User)
                .FirstAsync(t => t.TaskId == task.TaskId);

            return MapToTaskDto(createdTask);
        }

        public async Task<bool> UpdateTaskStatusAsync(int taskId, ProjectTaskStatus status, byte progress)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null)
            {
                return false;
            }

            task.Status = status;
            task.Progress = progress;
            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null)
            {
                return false;
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        // ============================================================
        // Scopes Operations
        // ============================================================
        public async Task<IEnumerable<ScopeDto>> GetScopesByProjectAsync(int projectId)
        {
            return await _context.ScopeItems
                .Where(s => s.ProjectId == projectId)
                .Include(s => s.Project)
                .Include(s => s.Creator)
                .Include(s => s.SubPoints)
                .Select(s => new ScopeDto
                {
                    ScopeId = s.ScopeId,
                    ProjectId = s.ProjectId,
                    ProjectName = s.Project != null ? s.Project.ProjectName : string.Empty,
                    Title = s.Title,
                    Description = s.Description,
                    Deadline = s.Deadline,
                    Progress = s.Progress,
                    Status = s.Status,
                    OrderIndex = s.OrderIndex,
                    CreatedBy = s.CreatedBy,
                    CreatorName = s.Creator != null ? s.Creator.Name : null,
                    SubPoints = s.SubPoints.Select(sp => new ScopeSubPointDto
                    {
                        Id = sp.Id,
                        SubText = sp.SubText,
                        IsDone = sp.IsDone,
                        OrderIndex = sp.OrderIndex
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<ScopeDto> CreateScopeAsync(ScopeCreateDto request, int creatorId)
        {
            var scope = new ScopeItem
            {
                ProjectId = request.ProjectId,
                Title = request.Title,
                Description = request.Description,
                Deadline = request.Deadline,
                Status = request.Status,
                Progress = 0,
                OrderIndex = request.OrderIndex,
                CreatedBy = creatorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.ScopeItems.Add(scope);
            await _context.SaveChangesAsync();

            // Add subpoints
            if (request.SubPoints != null && request.SubPoints.Count > 0)
            {
                int index = 0;
                foreach (var text in request.SubPoints)
                {
                    _context.ScopeSubPoints.Add(new ScopeSubPoint
                    {
                        ScopeId = scope.ScopeId,
                        SubText = text,
                        IsDone = false,
                        OrderIndex = index++
                    });
                }
                await _context.SaveChangesAsync();
            }

            var createdScope = await _context.ScopeItems
                .Include(s => s.Project)
                .Include(s => s.Creator)
                .Include(s => s.SubPoints)
                .FirstAsync(s => s.ScopeId == scope.ScopeId);

            return new ScopeDto
            {
                ScopeId = createdScope.ScopeId,
                ProjectId = createdScope.ProjectId,
                ProjectName = createdScope.Project?.ProjectName ?? string.Empty,
                Title = createdScope.Title,
                Description = createdScope.Description,
                Deadline = createdScope.Deadline,
                Progress = createdScope.Progress,
                Status = createdScope.Status,
                OrderIndex = createdScope.OrderIndex,
                CreatedBy = createdScope.CreatedBy,
                CreatorName = createdScope.Creator?.Name,
                SubPoints = createdScope.SubPoints.Select(sp => new ScopeSubPointDto
                {
                    Id = sp.Id,
                    SubText = sp.SubText,
                    IsDone = sp.IsDone,
                    OrderIndex = sp.OrderIndex
                }).ToList()
            };
        }

        public async Task<bool> ToggleSubPointAsync(int subPointId, bool isDone)
        {
            var sp = await _context.ScopeSubPoints.FindAsync(subPointId);
            if (sp == null)
            {
                return false;
            }

            sp.IsDone = isDone;
            await _context.SaveChangesAsync();

            // Proactively calculate progress for parent scope
            var scopeId = sp.ScopeId;
            var subpoints = await _context.ScopeSubPoints.Where(x => x.ScopeId == scopeId).ToListAsync();
            if (subpoints.Count > 0)
            {
                int doneCount = subpoints.Count(x => x.IsDone);
                var scope = await _context.ScopeItems.FindAsync(scopeId);
                if (scope != null)
                {
                    scope.Progress = (byte)((doneCount * 100) / subpoints.Count);
                    if (scope.Progress == 100)
                    {
                        scope.Status = ScopeStatus.Completed;
                    }
                    else if (scope.Progress > 0)
                    {
                        scope.Status = ScopeStatus.InProgress;
                    }
                    else
                    {
                        scope.Status = ScopeStatus.NotStarted;
                    }
                    await _context.SaveChangesAsync();
                }
            }

            return true;
        }

        // ============================================================
        // Milestones Operations
        // ============================================================
        public async Task<IEnumerable<MilestoneDto>> GetMilestonesByProjectAsync(int projectId)
        {
            return await _context.Milestones
                .Where(m => m.ProjectId == projectId)
                .Include(m => m.Project)
                .Include(m => m.ScopeItem)
                .Include(m => m.Creator)
                .Select(m => new MilestoneDto
                {
                    MilestoneId = m.MilestoneId,
                    ProjectId = m.ProjectId,
                    ProjectName = m.Project != null ? m.Project.ProjectName : string.Empty,
                    MilestoneName = m.MilestoneName,
                    Amount = m.Amount,
                    DueDate = m.DueDate,
                    Status = m.Status,
                    Progress = m.Progress,
                    LinkedScope = m.LinkedScope,
                    LinkedScopeTitle = m.ScopeItem != null ? m.ScopeItem.Title : null,
                    OrderIndex = m.OrderIndex,
                    CreatedBy = m.CreatedBy,
                    CreatorName = m.Creator != null ? m.Creator.Name : null
                })
                .ToListAsync();
        }

        public async Task<MilestoneDto> CreateMilestoneAsync(MilestoneCreateDto request, int creatorId)
        {
            var milestone = new Milestone
            {
                ProjectId = request.ProjectId,
                MilestoneName = request.MilestoneName,
                Amount = request.Amount,
                DueDate = request.DueDate,
                Status = request.Status,
                Progress = 0,
                LinkedScope = request.LinkedScope,
                OrderIndex = request.OrderIndex,
                CreatedBy = creatorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Milestones.Add(milestone);
            await _context.SaveChangesAsync();

            var createdMilestone = await _context.Milestones
                .Include(m => m.Project)
                .Include(m => m.ScopeItem)
                .Include(m => m.Creator)
                .FirstAsync(m => m.MilestoneId == milestone.MilestoneId);

            return new MilestoneDto
            {
                MilestoneId = createdMilestone.MilestoneId,
                ProjectId = createdMilestone.ProjectId,
                ProjectName = createdMilestone.Project != null ? createdMilestone.Project.ProjectName : string.Empty,
                MilestoneName = createdMilestone.MilestoneName,
                Amount = createdMilestone.Amount,
                DueDate = createdMilestone.DueDate,
                Status = createdMilestone.Status,
                Progress = createdMilestone.Progress,
                LinkedScope = createdMilestone.LinkedScope,
                LinkedScopeTitle = createdMilestone.ScopeItem != null ? createdMilestone.ScopeItem.Title : null,
                OrderIndex = createdMilestone.OrderIndex,
                CreatedBy = createdMilestone.CreatedBy,
                CreatorName = createdMilestone.Creator != null ? createdMilestone.Creator.Name : null
            };
        }

        // ============================================================
        // Action Points Operations
        // ============================================================
        public async Task<IEnumerable<ActionPointDto>> GetActionPointsByProjectAsync(int projectId)
        {
            return await _context.ActionPoints
                .Where(ap => ap.ProjectId == projectId)
                .Include(ap => ap.Project)
                .Include(ap => ap.ScopeItem)
                .Include(ap => ap.AssignedUser)
                .Include(ap => ap.Creator)
                .Select(ap => new ActionPointDto
                {
                    ActionId = ap.ActionId,
                    ProjectId = ap.ProjectId,
                    ProjectName = ap.Project != null ? ap.Project.ProjectName : string.Empty,
                    ScopeId = ap.ScopeId,
                    ScopeTitle = ap.ScopeItem != null ? ap.ScopeItem.Title : null,
                    Title = ap.Title,
                    Description = ap.Description,
                    AssignedTo = ap.AssignedTo,
                    AssignedUserName = ap.AssignedUser != null ? ap.AssignedUser.Name : null,
                    Priority = ap.Priority,
                    Status = ap.Status,
                    DueDate = ap.DueDate,
                    CreatedBy = ap.CreatedBy,
                    CreatorName = ap.Creator != null ? ap.Creator.Name : null
                })
                .ToListAsync();
        }

        public async Task<ActionPointDto> CreateActionPointAsync(ActionPointCreateDto request, int creatorId)
        {
            var ap = new ActionPoint
            {
                ProjectId = request.ProjectId,
                ScopeId = request.ScopeId,
                Title = request.Title,
                Description = request.Description,
                AssignedTo = request.AssignedTo,
                Priority = request.Priority,
                Status = request.Status,
                DueDate = request.DueDate,
                CreatedBy = creatorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.ActionPoints.Add(ap);
            await _context.SaveChangesAsync();

            var createdAp = await _context.ActionPoints
                .Include(a => a.Project)
                .Include(a => a.ScopeItem)
                .Include(a => a.AssignedUser)
                .Include(a => a.Creator)
                .FirstAsync(a => a.ActionId == ap.ActionId);

            return new ActionPointDto
            {
                ActionId = createdAp.ActionId,
                ProjectId = createdAp.ProjectId,
                ProjectName = createdAp.Project?.ProjectName ?? string.Empty,
                ScopeId = createdAp.ScopeId,
                ScopeTitle = createdAp.ScopeItem?.Title,
                Title = createdAp.Title,
                Description = createdAp.Description,
                AssignedTo = createdAp.AssignedTo,
                AssignedUserName = createdAp.AssignedUser?.Name,
                Priority = createdAp.Priority,
                Status = createdAp.Status,
                DueDate = createdAp.DueDate,
                CreatedBy = createdAp.CreatedBy,
                CreatorName = createdAp.Creator?.Name
            };
        }

        public async Task<bool> UpdateActionPointStatusAsync(int actionId, ActionStatus status)
        {
            var ap = await _context.ActionPoints.FindAsync(actionId);
            if (ap == null)
            {
                return false;
            }

            ap.Status = status;
            ap.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateTaskAsync(int taskId, TaskCreateDto request)
        {
            var task = await _context.Tasks.Include(t => t.Assignees).FirstOrDefaultAsync(t => t.TaskId == taskId);
            if (task == null) return false;

            task.TaskName = request.TaskName;
            task.ProjectId = request.ProjectId;
            task.Status = request.Status;
            task.Priority = request.Priority;
            task.DueDate = request.DueDate;
            task.Stage = request.Stage;
            task.Department = request.Department;
            task.RaisedBy = request.RaisedBy;
            task.Responsible = request.Responsible;
            task.ScopeId = request.ScopeId;
            task.MilestoneId = request.MilestoneId;
            task.Remarks = request.Remarks;
            task.Attachments = request.Attachments;
            task.Comments = request.Comments;
            task.Location = request.Location;
            task.UpdatedAt = DateTime.UtcNow;

            // Update assignees
            _context.TaskAssignees.RemoveRange(task.Assignees);
            if (request.AssigneeUserIds != null && request.AssigneeUserIds.Count > 0)
            {
                foreach (var userId in request.AssigneeUserIds)
                {
                    _context.TaskAssignees.Add(new TaskAssignee
                    {
                        TaskId = task.TaskId,
                        UserId = userId,
                        IndStatus = ProjectTaskStatus.NotStarted
                    });
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateScopeAsync(int scopeId, ScopeCreateDto request)
        {
            var scope = await _context.ScopeItems.Include(s => s.SubPoints).FirstOrDefaultAsync(s => s.ScopeId == scopeId);
            if (scope == null) return false;

            scope.Title = request.Title;
            scope.ProjectId = request.ProjectId;
            scope.Description = request.Description;
            scope.Deadline = request.Deadline;
            scope.Status = request.Status;
            scope.OrderIndex = request.OrderIndex;
            scope.UpdatedAt = DateTime.UtcNow;

            // Update subpoints
            _context.ScopeSubPoints.RemoveRange(scope.SubPoints);
            if (request.SubPoints != null && request.SubPoints.Count > 0)
            {
                int index = 0;
                foreach (var text in request.SubPoints)
                {
                    _context.ScopeSubPoints.Add(new ScopeSubPoint
                    {
                        ScopeId = scope.ScopeId,
                        SubText = text,
                        IsDone = false,
                        OrderIndex = index++
                    });
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateMilestoneAsync(int milestoneId, MilestoneCreateDto request)
        {
            var milestone = await _context.Milestones.FindAsync(milestoneId);
            if (milestone == null) return false;

            milestone.MilestoneName = request.MilestoneName;
            milestone.ProjectId = request.ProjectId;
            milestone.Amount = request.Amount;
            milestone.DueDate = request.DueDate;
            milestone.Status = request.Status;
            milestone.LinkedScope = request.LinkedScope;
            milestone.OrderIndex = request.OrderIndex;
            milestone.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateActionPointAsync(int actionId, ActionPointCreateDto request)
        {
            var ap = await _context.ActionPoints.FindAsync(actionId);
            if (ap == null) return false;

            ap.Title = request.Title;
            ap.ProjectId = request.ProjectId;
            ap.ScopeId = request.ScopeId;
            ap.Description = request.Description;
            ap.AssignedTo = request.AssignedTo;
            ap.Priority = request.Priority;
            ap.Status = request.Status;
            ap.DueDate = request.DueDate;
            ap.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteScopeAsync(int scopeId)
        {
            var item = await _context.ScopeItems.FindAsync(scopeId);
            if (item == null) return false;
            _context.ScopeItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteMilestoneAsync(int milestoneId)
        {
            var item = await _context.Milestones.FindAsync(milestoneId);
            if (item == null) return false;
            _context.Milestones.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteActionPointAsync(int actionId)
        {
            var item = await _context.ActionPoints.FindAsync(actionId);
            if (item == null) return false;
            _context.ActionPoints.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        // ============================================================
        // Mapper Helpers
        // ============================================================
        private static TaskDto MapToTaskDto(ProjectTask t)
        {
            return new TaskDto
            {
                TaskId = t.TaskId,
                ProjectId = t.ProjectId,
                ProjectName = t.Project?.ProjectName ?? string.Empty,
                TaskName = t.TaskName,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                Stage = t.Stage,
                Department = t.Department,
                RaisedBy = t.RaisedBy,
                Responsible = t.Responsible,
                Progress = t.Progress,
                ScopeId = t.ScopeId,
                ScopeTitle = t.ScopeItem?.Title,
                MilestoneId = t.MilestoneId,
                MilestoneName = t.Milestone?.MilestoneName,
                Remarks = t.Remarks,
                Attachments = t.Attachments,
                Comments = t.Comments,
                Location = t.Location,
                CreatedBy = t.CreatedBy,
                CreatorName = t.Creator?.Name,
                Assignees = t.Assignees.Select(a => new TaskAssigneeDto
                {
                    UserId = a.UserId,
                    Name = a.User?.Name ?? string.Empty,
                    IndStatus = a.IndStatus
                }).ToList()
            };
        }
    }
}
