using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resource_Management.DTOs.Management;
using Resource_Management.Interfaces;
using Resource_Management.Models.Enums;

namespace Resource_Management.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // ============================================================
        // Tasks
        // ============================================================
        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetProjectTasks(int projectId)
        {
            var tasks = await _taskService.GetTasksByProjectAsync(projectId);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound(new { message = "Task not found" });
            }
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> SaveTask([FromBody] TaskCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.TaskId.HasValue && request.TaskId.Value > 0)
            {
                var success = await _taskService.UpdateTaskAsync(request.TaskId.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Task not found for update" });
                }
                var updated = await _taskService.GetTaskByIdAsync(request.TaskId.Value);
                return Ok(updated);
            }
            else
            {
                int userId = GetCurrentUserId();
                var created = await _taskService.CreateTaskAsync(request, userId);
                return CreatedAtAction(nameof(GetById), new { id = created.TaskId }, created);
            }
        }

        [HttpPost("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromQuery] ProjectTaskStatus status, [FromQuery] byte progress)
        {
            var success = await _taskService.UpdateTaskStatusAsync(id, status, progress);
            if (!success)
            {
                return NotFound(new { message = "Task not found" });
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var success = await _taskService.DeleteTaskAsync(id);
            if (!success)
            {
                return NotFound(new { message = "Task not found" });
            }
            return NoContent();
        }

        // ============================================================
        // Scopes
        // ============================================================
        [HttpGet("project/{projectId}/scopes")]
        public async Task<IActionResult> GetProjectScopes(int projectId)
        {
            var scopes = await _taskService.GetScopesByProjectAsync(projectId);
            return Ok(scopes);
        }

        [HttpPost("scopes")]
        public async Task<IActionResult> SaveScope([FromBody] ScopeCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.ScopeId.HasValue && request.ScopeId.Value > 0)
            {
                var success = await _taskService.UpdateScopeAsync(request.ScopeId.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Scope not found for update" });
                }
                return Ok(new { message = "Scope updated successfully" });
            }
            else
            {
                int userId = GetCurrentUserId();
                var created = await _taskService.CreateScopeAsync(request, userId);
                return Ok(created);
            }
        }

        [HttpPost("subpoints/{subPointId}/toggle")]
        public async Task<IActionResult> ToggleSubPoint(int subPointId, [FromQuery] bool isDone)
        {
            var success = await _taskService.ToggleSubPointAsync(subPointId, isDone);
            if (!success)
            {
                return NotFound(new { message = "Subpoint checklist item not found" });
            }
            return NoContent();
        }

        // ============================================================
        // Milestones
        // ============================================================
        [HttpGet("project/{projectId}/milestones")]
        public async Task<IActionResult> GetProjectMilestones(int projectId)
        {
            var milestones = await _taskService.GetMilestonesByProjectAsync(projectId);
            return Ok(milestones);
        }

        [HttpPost("milestones")]
        public async Task<IActionResult> SaveMilestone([FromBody] MilestoneCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.MilestoneId.HasValue && request.MilestoneId.Value > 0)
            {
                var success = await _taskService.UpdateMilestoneAsync(request.MilestoneId.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Milestone not found for update" });
                }
                return Ok(new { message = "Milestone updated successfully" });
            }
            else
            {
                int userId = GetCurrentUserId();
                var created = await _taskService.CreateMilestoneAsync(request, userId);
                return Ok(created);
            }
        }

        // ============================================================
        // Action Points
        // ============================================================
        [HttpGet("project/{projectId}/actionpoints")]
        public async Task<IActionResult> GetProjectActionPoints(int projectId)
        {
            var actionPoints = await _taskService.GetActionPointsByProjectAsync(projectId);
            return Ok(actionPoints);
        }

        [HttpPost("actionpoints")]
        public async Task<IActionResult> SaveActionPoint([FromBody] ActionPointCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.ActionId.HasValue && request.ActionId.Value > 0)
            {
                var success = await _taskService.UpdateActionPointAsync(request.ActionId.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Action point not found for update" });
                }
                return Ok(new { message = "Action point updated successfully" });
            }
            else
            {
                int userId = GetCurrentUserId();
                var created = await _taskService.CreateActionPointAsync(request, userId);
                return Ok(created);
            }
        }

        [HttpPost("actionpoints/{actionId}/status")]
        public async Task<IActionResult> UpdateActionPointStatus(int actionId, [FromQuery] ActionStatus status)
        {
            var success = await _taskService.UpdateActionPointStatusAsync(actionId, status);
            if (!success)
            {
                return NotFound(new { message = "Action point not found" });
            }
            return NoContent();
        }

        [HttpDelete("scopes/{id}")]
        public async Task<IActionResult> DeleteScope(int id)
        {
            var success = await _taskService.DeleteScopeAsync(id);
            if (!success)
            {
                return NotFound(new { message = "Scope not found" });
            }
            return NoContent();
        }

        [HttpDelete("milestones/{id}")]
        public async Task<IActionResult> DeleteMilestone(int id)
        {
            var success = await _taskService.DeleteMilestoneAsync(id);
            if (!success)
            {
                return NotFound(new { message = "Milestone not found" });
            }
            return NoContent();
        }

        [HttpDelete("actionpoints/{id}")]
        public async Task<IActionResult> DeleteActionPoint(int id)
        {
            var success = await _taskService.DeleteActionPointAsync(id);
            if (!success)
            {
                return NotFound(new { message = "Action point not found" });
            }
            return NoContent();
        }

        // Helper
        private int GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdStr, out int id) ? id : 1;
        }
    }
}
