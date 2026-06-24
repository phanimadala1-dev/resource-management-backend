using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Resource_Management.Data;
using Resource_Management.DTOs.Core;
using Resource_Management.DTOs.Management;
using Resource_Management.Interfaces;
using Resource_Management.Models.Entities.Core;

namespace Resource_Management.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;

        public ProjectService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
        {
            var projects = await _context.Projects
                .Include(p => p.Branch)
                .Include(p => p.Creator)
                .ToListAsync();

            return projects.Select(p => MapToDto(p));
        }

        public async Task<ProjectDto?> GetProjectByIdAsync(int id)
        {
            var p = await _context.Projects
                .Include(p => p.Branch)
                .Include(p => p.Creator)
                .FirstOrDefaultAsync(proj => proj.ProjectId == id);

            return p == null ? null : MapToDto(p);
        }

        public async Task<ProjectDto> CreateProjectAsync(ProjectCreateDto request, int creatorId)
        {
            var project = new Project
            {
                ProjectCode = request.ProjectCode,
                ProjectName = request.ProjectName,
                BranchId = request.BranchId,
                Icon = request.Icon,
                Status = request.Status,
                ProjectType = request.ProjectType,
                TechStack = request.TechStack,
                ClientName = request.ClientName,
                ProjectManager = request.ProjectManager,
                StartDate = request.StartDate,
                TargetGoLive = request.TargetGoLive,
                Description = request.Description,
                CreatedBy = creatorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            var createdProject = await _context.Projects
                .Include(p => p.Branch)
                .Include(p => p.Creator)
                .FirstAsync(p => p.ProjectId == project.ProjectId);

            return MapToDto(createdProject);
        }

        public async Task<bool> UpdateProjectAsync(int id, ProjectCreateDto request)
        {
            var p = await _context.Projects.FindAsync(id);
            if (p == null)
            {
                return false;
            }

            p.ProjectCode = request.ProjectCode;
            p.ProjectName = request.ProjectName;
            p.BranchId = request.BranchId;
            p.Icon = request.Icon;
            p.Status = request.Status;
            p.ProjectType = request.ProjectType;
            p.TechStack = request.TechStack;
            p.ClientName = request.ClientName;
            p.ProjectManager = request.ProjectManager;
            p.StartDate = request.StartDate;
            p.TargetGoLive = request.TargetGoLive;
            p.Description = request.Description;
            p.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            var p = await _context.Projects.FindAsync(id);
            if (p == null)
            {
                return false;
            }

            _context.Projects.Remove(p);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignUsersToProjectAsync(int projectId, List<int> userIds)
        {
            var projectExists = await _context.Projects.AnyAsync(p => p.ProjectId == projectId);
            if (!projectExists)
            {
                return false;
            }

            // Remove existing assignments
            var existingAssignments = _context.UserAssignedProjects.Where(uap => uap.ProjectId == projectId);
            _context.UserAssignedProjects.RemoveRange(existingAssignments);

            // Add new assignments
            foreach (var userId in userIds)
            {
                var userExists = await _context.Users.AnyAsync(u => u.UserId == userId);
                if (userExists)
                {
                    _context.UserAssignedProjects.Add(new UserAssignedProject
                    {
                        ProjectId = projectId,
                        UserId = userId,
                        AssignedAt = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<UserDto>> GetProjectTeamMembersAsync(int projectId)
        {
            return await _context.UserAssignedProjects
                .Where(uap => uap.ProjectId == projectId)
                .Include(uap => uap.User)
                .ThenInclude(u => u.Role)
                .Include(uap => uap.User.Branch)
                .Select(uap => new UserDto
                {
                    UserId = uap.User!.UserId,
                    UserCode = uap.User.UserCode,
                    Name = uap.User.Name,
                    Email = uap.User.Email,
                    Phone = uap.User.Phone,
                    RoleId = uap.User.RoleId,
                    RoleName = uap.User.Role!.RoleName,
                    BranchId = uap.User.BranchId,
                    BranchName = uap.User.Branch != null ? uap.User.Branch.BranchName : null,
                    Department = uap.User.Department,
                    Designation = uap.User.Designation,
                    Location = uap.User.Location,
                    Status = uap.User.Status,
                    IsActive = uap.User.IsActive
                })
                .ToListAsync();
        }

        public async Task<ProjectCustomerInfoDto?> GetCustomerInfoAsync(int projectId)
        {
            var info = await _context.ProjectCustomerInfos.FirstOrDefaultAsync(p => p.ProjectId == projectId);
            return info == null ? null : MapCustomerInfo(info);
        }

        public async Task<ProjectCustomerInfoDto> SaveCustomerInfoAsync(ProjectCustomerInfoCreateDto request)
        {
            var notesJson = BuildCustomerInfoNotesJson(request);
            var info = await _context.ProjectCustomerInfos
                .FirstOrDefaultAsync(p => p.ProjectId == request.ProjectId);

            if (info == null)
            {
                info = new ProjectCustomerInfo { ProjectId = request.ProjectId };
                ApplyCustomerInfoFields(info, request, notesJson);
                _context.ProjectCustomerInfos.Add(info);
            }
            else
            {
                ApplyCustomerInfoFields(info, request, notesJson);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsDuplicateProjectCustomerInfo(ex))
            {
                foreach (var entry in ex.Entries)
                {
                    entry.State = EntityState.Detached;
                }

                var existing = await _context.ProjectCustomerInfos
                    .FirstOrDefaultAsync(p => p.ProjectId == request.ProjectId)
                    ?? throw new InvalidOperationException(
                        $"Customer info for project {request.ProjectId} could not be saved.");

                ApplyCustomerInfoFields(existing, request, notesJson);
                await _context.SaveChangesAsync();
                info = existing;
            }

            return MapCustomerInfo(info);
        }

        private static string BuildCustomerInfoNotesJson(ProjectCustomerInfoCreateDto request)
        {
            return JsonSerializer.Serialize(new
            {
                contractValue = request.ContractValue,
                startDate = request.StartDate?.ToString("yyyy-MM-dd"),
                endDate = request.EndDate?.ToString("yyyy-MM-dd"),
                notes = request.Notes
            });
        }

        private static void ApplyCustomerInfoFields(
            ProjectCustomerInfo info,
            ProjectCustomerInfoCreateDto request,
            string notesJson)
        {
            info.ContactName = request.ContactName;
            info.ContactEmail = request.ContactEmail;
            info.ContactPhone = request.ContactPhone;
            info.Organization = request.Organization ?? request.ContactName;
            info.Address = request.Address;
            info.Notes = notesJson;
            info.UpdatedAt = DateTime.UtcNow;
        }

        private static bool IsDuplicateProjectCustomerInfo(DbUpdateException ex)
        {
            for (var inner = ex.InnerException; inner != null; inner = inner.InnerException)
            {
                if (inner.Message.Contains("uq_pci_project", StringComparison.OrdinalIgnoreCase)
                    || inner.Message.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static ProjectCustomerInfoDto MapCustomerInfo(ProjectCustomerInfo info)
        {
            decimal? contractValue = null;
            DateTime? startDate = null;
            DateTime? endDate = null;
            string? notes = info.Notes;

            if (!string.IsNullOrEmpty(info.Notes))
            {
                try
                {
                    using var doc = JsonDocument.Parse(info.Notes);
                    var root = doc.RootElement;
                    if (root.TryGetProperty("contractValue", out var cv) && cv.ValueKind == JsonValueKind.Number)
                        contractValue = cv.GetDecimal();
                    if (root.TryGetProperty("startDate", out var sd) && DateTime.TryParse(sd.GetString(), out var sdt))
                        startDate = sdt;
                    if (root.TryGetProperty("endDate", out var ed) && DateTime.TryParse(ed.GetString(), out var edt))
                        endDate = edt;
                    if (root.TryGetProperty("notes", out var n))
                        notes = n.GetString();
                }
                catch { }
            }

            return new ProjectCustomerInfoDto
            {
                Id = info.Id,
                ProjectId = info.ProjectId,
                ContactName = info.ContactName,
                ContactEmail = info.ContactEmail,
                ContactPhone = info.ContactPhone,
                Organization = info.Organization,
                Address = info.Address,
                Notes = notes,
                ContractValue = contractValue,
                StartDate = startDate,
                EndDate = endDate,
                UpdatedAt = info.UpdatedAt
            };
        }

        private static ProjectDto MapToDto(Project p)
        {
            return new ProjectDto
            {
                ProjectId = p.ProjectId,
                ProjectCode = p.ProjectCode,
                ProjectName = p.ProjectName,
                BranchId = p.BranchId,
                BranchName = p.Branch?.BranchName,
                Icon = p.Icon,
                Status = p.Status,
                ProjectType = p.ProjectType,
                TechStack = p.TechStack,
                ClientName = p.ClientName,
                ProjectManager = p.ProjectManager,
                StartDate = p.StartDate,
                TargetGoLive = p.TargetGoLive,
                Description = p.Description,
                CreatedBy = p.CreatedBy,
                CreatorName = p.Creator?.Name,
                CreatedAt = p.CreatedAt
            };
        }
    }
}
