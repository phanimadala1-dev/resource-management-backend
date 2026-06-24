using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Resource_Management.DTOs.Management;
using Resource_Management.Models.Enums;

namespace Resource_Management.Interfaces
{
    public interface IHRService
    {
        // Attendance
        Task<IEnumerable<AttendanceDto>> GetAttendanceByDateAsync(DateTime date);
        Task<AttendanceDto> RecordAttendanceAsync(AttendanceCreateDto request);
        Task<bool> UpdateAttendanceAsync(int attendanceId, AttendanceCreateDto request);

        // Leaves
        Task<IEnumerable<LeaveDto>> GetLeavesAsync();
        Task<LeaveDto> ApplyLeaveAsync(LeaveCreateDto request);
        Task<bool> UpdateLeaveAsync(int leaveId, LeaveCreateDto request);
        Task<bool> ActionLeaveAsync(int leaveId, LeaveStatus status, int approverId);

        // Reports
        Task<IEnumerable<ReportDto>> GetReportsByProjectAsync(int projectId);
        Task<ReportDto> SubmitReportAsync(ReportCreateDto request, int userId);
        Task<bool> UpdateReportAsync(int reportId, ReportCreateDto request);

        // Announcements
        Task<IEnumerable<AnnouncementDto>> GetAnnouncementsAsync();
        Task<AnnouncementDto> PostAnnouncementAsync(AnnouncementCreateDto request, int posterId);
        Task<bool> UpdateAnnouncementAsync(int annId, AnnouncementCreateDto request);
    }
}
