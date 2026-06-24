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
    public class HRController : ControllerBase
    {
        private readonly IHRService _hrService;

        public HRController(IHRService hrService)
        {
            _hrService = hrService;
        }

        // ============================================================
        // Attendance
        // ============================================================
        [HttpGet("attendance")]
        public async Task<IActionResult> GetAttendance([FromQuery] DateTime? date)
        {
            var targetDate = date ?? DateTime.Today;
            var attendance = await _hrService.GetAttendanceByDateAsync(targetDate);
            return Ok(attendance);
        }

        [HttpPost("attendance")]
        public async Task<IActionResult> SaveAttendance([FromBody] AttendanceCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                var success = await _hrService.UpdateAttendanceAsync(request.Id.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Attendance record not found for update" });
                }
                return Ok(new { message = "Attendance record updated successfully" });
            }
            else
            {
                var result = await _hrService.RecordAttendanceAsync(request);
                return Ok(result);
            }
        }

        // ============================================================
        // Leaves
        // ============================================================
        [HttpGet("leaves")]
        public async Task<IActionResult> GetLeaves()
        {
            var leaves = await _hrService.GetLeavesAsync();
            return Ok(leaves);
        }

        [HttpPost("leaves")]
        public async Task<IActionResult> SaveLeave([FromBody] LeaveCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                var success = await _hrService.UpdateLeaveAsync(request.Id.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Leave request not found for update" });
                }
                return Ok(new { message = "Leave request updated successfully" });
            }
            else
            {
                var created = await _hrService.ApplyLeaveAsync(request);
                return Ok(created);
            }
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpPost("leaves/{leaveId}/action")]
        public async Task<IActionResult> ActionLeave(int leaveId, [FromBody] LeaveActionDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            int approverId = GetCurrentUserId();
            var success = await _hrService.ActionLeaveAsync(leaveId, request.Status, approverId);
            if (!success)
            {
                return NotFound(new { message = "Leave request not found" });
            }
            return NoContent();
        }

        // ============================================================
        // Reports
        // ============================================================
        [HttpGet("project/{projectId}/reports")]
        public async Task<IActionResult> GetProjectReports(int projectId)
        {
            var reports = await _hrService.GetReportsByProjectAsync(projectId);
            return Ok(reports);
        }

        [HttpPost("reports")]
        public async Task<IActionResult> SaveReport([FromBody] ReportCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.ReportId.HasValue && request.ReportId.Value > 0)
            {
                var success = await _hrService.UpdateReportAsync(request.ReportId.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Report not found for update" });
                }
                return Ok(new { message = "Report updated successfully" });
            }
            else
            {
                int userId = GetCurrentUserId();
                var created = await _hrService.SubmitReportAsync(request, userId);
                return Ok(created);
            }
        }

        // ============================================================
        // Announcements
        // ============================================================
        [HttpGet("announcements")]
        public async Task<IActionResult> GetAnnouncements()
        {
            var announcements = await _hrService.GetAnnouncementsAsync();
            return Ok(announcements);
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpPost("announcements")]
        public async Task<IActionResult> SaveAnnouncement([FromBody] AnnouncementCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.AnnId.HasValue && request.AnnId.Value > 0)
            {
                var success = await _hrService.UpdateAnnouncementAsync(request.AnnId.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Announcement not found for update" });
                }
                return Ok(new { message = "Announcement updated successfully" });
            }
            else
            {
                int userId = GetCurrentUserId();
                var created = await _hrService.PostAnnouncementAsync(request, userId);
                return Ok(created);
            }
        }

        // Helper
        private int GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdStr, out int id) ? id : 1;
        }
    }
}
