using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Resource_Management.Data;
using Resource_Management.DTOs.Management;
using Resource_Management.Models.Entities.Management;

namespace Resource_Management.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuditLogsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAuditLogs([FromQuery] int? projectId, [FromQuery] string? action)
        {
            // Retrieve latest 200 logs
            var logs = await _context.AuditLogs
                .Include(al => al.User)
                .OrderByDescending(al => al.CreatedAt)
                .Take(200)
                .ToListAsync();

            var result = new List<object>();

            foreach (var log in logs)
            {
                if (!string.IsNullOrEmpty(log.NewValue))
                {
                    try
                    {
                        var entry = JsonSerializer.Deserialize<JsonElement>(log.NewValue);
                        
                        // Parse values to match filter if supplied
                        string? entryAction = entry.TryGetProperty("action", out var actProp) ? actProp.GetString() : null;
                        int? entryProjId = entry.TryGetProperty("projectId", out var projProp) && projProp.ValueKind == JsonValueKind.Number ? projProp.GetInt32() :
                                            entry.TryGetProperty("projectId", out var projPropStr) && projPropStr.ValueKind == JsonValueKind.String && int.TryParse(projPropStr.GetString(), out var pVal) ? pVal : (int?)null;

                        if (projectId.HasValue && entryProjId != projectId.Value)
                        {
                            continue;
                        }

                        if (!string.IsNullOrEmpty(action) && (entryAction == null || !entryAction.StartsWith(action, StringComparison.OrdinalIgnoreCase)))
                        {
                            continue;
                        }

                        result.Add(entry);
                        continue;
                    }
                    catch
                    {
                        // Fall back to database column mapping if JSON is invalid
                    }
                }

                // Database column fallback
                string? actorCode = log.User?.UserCode ?? "system";
                string? actorName = log.User?.Name ?? "System";
                
                if (projectId.HasValue)
                {
                    // If project filter is requested but we have no project id in the base model, skip
                    continue;
                }

                if (!string.IsNullOrEmpty(action) && !log.Action.StartsWith(action, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                result.Add(new
                {
                    timestamp = log.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                    actorId = actorCode,
                    actorName = actorName,
                    role = log.User?.RoleId == 1 ? "admin" : log.User?.RoleId == 2 ? "team_lead" : "employee",
                    branch = "vijayawada",
                    action = log.Action,
                    entityType = log.EntityType ?? "general",
                    entityId = log.EntityId?.ToString() ?? "",
                    projectId = (int?)null,
                    summary = $"{log.EntityType} action: {log.Action}"
                });
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuditLog([FromBody] AuditLogCreateDto request)
        {
            if (request == null)
            {
                return BadRequest("Invalid audit entry");
            }

            // Find matching user ID
            int? resolvedUserId = null;
            if (!string.IsNullOrEmpty(request.ActorId))
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserCode == request.ActorId || u.Email == request.ActorId);
                if (user != null)
                {
                    resolvedUserId = user.UserId;
                }
            }

            if (!resolvedUserId.HasValue)
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdStr, out int jwtUserId))
                {
                    resolvedUserId = jwtUserId;
                }
            }

            // Parse entity ID if possible
            int? resolvedEntityId = null;
            if (int.TryParse(request.EntityId, out int eid))
            {
                resolvedEntityId = eid;
            }

            // Parse timestamp
            DateTime resolvedTimestamp = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(request.Timestamp) && DateTime.TryParse(request.Timestamp, out var parsedTime))
            {
                resolvedTimestamp = parsedTime.ToUniversalTime();
            }

            // Store full request payload in NewValue JSON string for perfect roundtripping of custom fields
            string fullPayloadJson = JsonSerializer.Serialize(request);

            var auditRecord = new AuditLog
            {
                UserId = resolvedUserId,
                Action = request.Action,
                EntityType = request.EntityType ?? "general",
                EntityId = resolvedEntityId,
                NewValue = fullPayloadJson,
                CreatedAt = resolvedTimestamp
            };

            _context.AuditLogs.Add(auditRecord);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Audit log created successfully" });
        }
    }
}
