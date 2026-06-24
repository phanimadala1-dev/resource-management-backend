using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resource_Management.DTOs.Core;
using Resource_Management.DTOs.Management;
using Resource_Management.Interfaces;

namespace Resource_Management.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectService.GetAllProjectsAsync();
            return Ok(projects);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                return NotFound(new { message = "Project not found" });
            }
            return Ok(project);
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] ProjectCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.ProjectId.HasValue && request.ProjectId.Value > 0)
            {
                var success = await _projectService.UpdateProjectAsync(request.ProjectId.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Project not found for update" });
                }

                var updatedProject = await _projectService.GetProjectByIdAsync(request.ProjectId.Value);
                return Ok(updatedProject);
            }
            else
            {
                // Extract creator user ID from JWT Token
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int creatorId = int.TryParse(userIdStr, out int id) ? id : 1; // Default to seed admin if not resolved

                var created = await _projectService.CreateProjectAsync(request, creatorId);
                return CreatedAtAction(nameof(GetById), new { id = created.ProjectId }, created);
            }
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _projectService.DeleteProjectAsync(id);
            if (!success)
            {
                return NotFound(new { message = "Project not found" });
            }
            return NoContent();
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpPost("{id}/assign-team")]
        public async Task<IActionResult> AssignTeam(int id, [FromBody] List<int> userIds)
        {
            var success = await _projectService.AssignUsersToProjectAsync(id, userIds);
            if (!success)
            {
                return NotFound(new { message = "Project not found or invalid team assignment request" });
            }
            return Ok(new { message = "Team members updated successfully" });
        }

        [HttpGet("{id}/team")]
        public async Task<IActionResult> GetTeam(int id)
        {
            var team = await _projectService.GetProjectTeamMembersAsync(id);
            return Ok(team);
        }

        [HttpGet("{id}/customer-info")]
        public async Task<IActionResult> GetCustomerInfo(int id)
        {
            var info = await _projectService.GetCustomerInfoAsync(id);
            if (info == null) return Ok(new { });
            return Ok(info);
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpPost("{id}/customer-info")]
        public async Task<IActionResult> SaveCustomerInfo(int id, [FromBody] ProjectCustomerInfoCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            request.ProjectId = id;
            var saved = await _projectService.SaveCustomerInfoAsync(request);
            return Ok(saved);
        }
    }
}
