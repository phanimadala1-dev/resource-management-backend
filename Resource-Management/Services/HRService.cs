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
    public class HRService : IHRService
    {
        private readonly AppDbContext _context;

        public HRService(AppDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // Attendance
        // ============================================================
        public async Task<IEnumerable<AttendanceDto>> GetAttendanceByDateAsync(DateTime date)
        {
            var targetDate = date.Date;
            return await _context.Attendances
                .Where(a => a.AttDate.Date == targetDate)
                .Include(a => a.User)
                .Select(a => new AttendanceDto
                {
                    Id = a.Id,
                    UserId = a.UserId,
                    UserName = a.User != null ? a.User.Name : string.Empty,
                    AttDate = a.AttDate,
                    CheckIn = a.CheckIn,
                    CheckOut = a.CheckOut,
                    Status = a.Status,
                    Location = a.Location,
                    Notes = a.Notes
                })
                .ToListAsync();
        }

        public async Task<AttendanceDto> RecordAttendanceAsync(AttendanceCreateDto request)
        {
            var targetDate = request.AttDate.Date;
            // Check if record exists for user on that day
            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.UserId == request.UserId && a.AttDate.Date == targetDate);

            if (attendance == null)
            {
                attendance = new Attendance
                {
                    UserId = request.UserId,
                    AttDate = targetDate,
                    CheckIn = request.CheckIn,
                    CheckOut = request.CheckOut,
                    Status = request.Status,
                    Location = request.Location,
                    Notes = request.Notes,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Attendances.Add(attendance);
            }
            else
            {
                // Update check out or status
                if (request.CheckIn.HasValue) attendance.CheckIn = request.CheckIn.Value;
                if (request.CheckOut.HasValue) attendance.CheckOut = request.CheckOut.Value;
                attendance.Status = request.Status;
                attendance.Location = request.Location;
                attendance.Notes = request.Notes;
                attendance.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            var createdAtt = await _context.Attendances
                .Include(a => a.User)
                .FirstAsync(a => a.Id == attendance.Id);

            return new AttendanceDto
            {
                Id = createdAtt.Id,
                UserId = createdAtt.UserId,
                UserName = createdAtt.User?.Name ?? string.Empty,
                AttDate = createdAtt.AttDate,
                CheckIn = createdAtt.CheckIn,
                CheckOut = createdAtt.CheckOut,
                Status = createdAtt.Status,
                Location = createdAtt.Location,
                Notes = createdAtt.Notes
            };
        }

        // ============================================================
        // Leaves
        // ============================================================
        public async Task<IEnumerable<LeaveDto>> GetLeavesAsync()
        {
            return await _context.Leaves
                .Include(l => l.User)
                .Include(l => l.Approver)
                .Select(l => new LeaveDto
                {
                    Id = l.Id,
                    UserId = l.UserId,
                    UserName = l.User != null ? l.User.Name : string.Empty,
                    LeaveType = l.LeaveType,
                    FromDate = l.FromDate,
                    ToDate = l.ToDate,
                    Reason = l.Reason,
                    Status = l.Status,
                    ApprovedBy = l.ApprovedBy,
                    ApproverName = l.Approver != null ? l.Approver.Name : null,
                    ApprovedAt = l.ApprovedAt,
                    CreatedAt = l.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<LeaveDto> ApplyLeaveAsync(LeaveCreateDto request)
        {
            var leave = new Leave
            {
                UserId = request.UserId,
                LeaveType = request.LeaveType,
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Reason = request.Reason,
                Status = LeaveStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Leaves.Add(leave);
            await _context.SaveChangesAsync();

            var createdLeave = await _context.Leaves
                .Include(l => l.User)
                .FirstAsync(l => l.Id == leave.Id);

            return new LeaveDto
            {
                Id = createdLeave.Id,
                UserId = createdLeave.UserId,
                UserName = createdLeave.User?.Name ?? string.Empty,
                LeaveType = createdLeave.LeaveType,
                FromDate = createdLeave.FromDate,
                ToDate = createdLeave.ToDate,
                Reason = createdLeave.Reason,
                Status = createdLeave.Status,
                CreatedAt = createdLeave.CreatedAt
            };
        }

        public async Task<bool> ActionLeaveAsync(int leaveId, LeaveStatus status, int approverId)
        {
            var leave = await _context.Leaves.FindAsync(leaveId);
            if (leave == null)
            {
                return false;
            }

            leave.Status = status;
            leave.ApprovedBy = approverId;
            leave.ApprovedAt = DateTime.UtcNow;
            leave.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        // ============================================================
        // Reports
        // ============================================================
        public async Task<IEnumerable<ReportDto>> GetReportsByProjectAsync(int projectId)
        {
            return await _context.Reports
                .Where(r => r.ProjectId == projectId)
                .Include(r => r.Project)
                .Include(r => r.User)
                .Select(r => new ReportDto
                {
                    ReportId = r.ReportId,
                    ProjectId = r.ProjectId,
                    ProjectName = r.Project != null ? r.Project.ProjectName : string.Empty,
                    UserId = r.UserId,
                    UserName = r.User != null ? r.User.Name : null,
                    ReportDate = r.ReportDate,
                    Department = r.Department,
                    UpdateText = r.UpdateText
                })
                .ToListAsync();
        }

        public async Task<ReportDto> SubmitReportAsync(ReportCreateDto request, int userId)
        {
            var report = new Report
            {
                ProjectId = request.ProjectId,
                UserId = userId,
                ReportDate = request.ReportDate,
                Department = request.Department,
                UpdateText = request.UpdateText,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            var createdReport = await _context.Reports
                .Include(r => r.Project)
                .Include(r => r.User)
                .FirstAsync(r => r.ReportId == report.ReportId);

            return new ReportDto
            {
                ReportId = createdReport.ReportId,
                ProjectId = createdReport.ProjectId,
                ProjectName = createdReport.Project?.ProjectName ?? string.Empty,
                UserId = createdReport.UserId,
                UserName = createdReport.User?.Name,
                ReportDate = createdReport.ReportDate,
                Department = createdReport.Department,
                UpdateText = createdReport.UpdateText
            };
        }

        // ============================================================
        // Announcements
        // ============================================================
        public async Task<IEnumerable<AnnouncementDto>> GetAnnouncementsAsync()
        {
            return await _context.Announcements
                .Include(a => a.Poster)
                .OrderByDescending(a => a.IsPinned)
                .ThenByDescending(a => a.CreatedAt)
                .Select(a => new AnnouncementDto
                {
                    AnnId = a.AnnId,
                    Title = a.Title,
                    Body = a.Body,
                    Priority = a.Priority,
                    TargetRoles = a.TargetRoles,
                    TargetBranches = a.TargetBranches,
                    IsPinned = a.IsPinned,
                    PostedBy = a.PostedBy,
                    PosterName = a.Poster != null ? a.Poster.Name : null,
                    ExpiresAt = a.ExpiresAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<AnnouncementDto> PostAnnouncementAsync(AnnouncementCreateDto request, int posterId)
        {
            var ann = new Announcement
            {
                Title = request.Title,
                Body = request.Body,
                Priority = request.Priority,
                TargetRoles = request.TargetRoles,
                TargetBranches = request.TargetBranches,
                IsPinned = request.IsPinned,
                PostedBy = posterId,
                ExpiresAt = request.ExpiresAt,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Announcements.Add(ann);
            await _context.SaveChangesAsync();

            var createdAnn = await _context.Announcements
                .Include(a => a.Poster)
                .FirstAsync(a => a.AnnId == ann.AnnId);

            return new AnnouncementDto
            {
                AnnId = createdAnn.AnnId,
                Title = createdAnn.Title,
                Body = createdAnn.Body,
                Priority = createdAnn.Priority,
                TargetRoles = createdAnn.TargetRoles,
                TargetBranches = createdAnn.TargetBranches,
                IsPinned = createdAnn.IsPinned,
                PostedBy = createdAnn.PostedBy,
                PosterName = createdAnn.Poster?.Name,
                ExpiresAt = createdAnn.ExpiresAt,
                CreatedAt = createdAnn.CreatedAt
            };
        }

        public async Task<bool> UpdateAttendanceAsync(int attendanceId, AttendanceCreateDto request)
        {
            var att = await _context.Attendances.FindAsync(attendanceId);
            if (att == null) return false;

            att.UserId = request.UserId;
            att.AttDate = request.AttDate.Date;
            att.CheckIn = request.CheckIn;
            att.CheckOut = request.CheckOut;
            att.Status = request.Status;
            att.Location = request.Location;
            att.Notes = request.Notes;
            att.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateLeaveAsync(int leaveId, LeaveCreateDto request)
        {
            var leave = await _context.Leaves.FindAsync(leaveId);
            if (leave == null) return false;

            leave.UserId = request.UserId;
            leave.LeaveType = request.LeaveType;
            leave.FromDate = request.FromDate;
            leave.ToDate = request.ToDate;
            leave.Reason = request.Reason;
            leave.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateReportAsync(int reportId, ReportCreateDto request)
        {
            var report = await _context.Reports.FindAsync(reportId);
            if (report == null) return false;

            report.ProjectId = request.ProjectId;
            report.ReportDate = request.ReportDate;
            report.Department = request.Department;
            report.UpdateText = request.UpdateText;
            report.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAnnouncementAsync(int annId, AnnouncementCreateDto request)
        {
            var ann = await _context.Announcements.FindAsync(annId);
            if (ann == null) return false;

            ann.Title = request.Title;
            ann.Body = request.Body;
            ann.Priority = request.Priority;
            ann.TargetRoles = request.TargetRoles;
            ann.TargetBranches = request.TargetBranches;
            ann.IsPinned = request.IsPinned;
            ann.ExpiresAt = request.ExpiresAt;
            ann.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
