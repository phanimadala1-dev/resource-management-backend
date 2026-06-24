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
    public class FinanceService : IFinanceService
    {
        private readonly AppDbContext _context;

        public FinanceService(AppDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // Invoices
        // ============================================================
        public async Task<IEnumerable<InvoiceDto>> GetInvoicesByProjectAsync(int projectId)
        {
            return await _context.Invoices
                .Where(i => i.ProjectId == projectId)
                .Include(i => i.Project)
                .Include(i => i.Milestone)
                .Include(i => i.Creator)
                .Select(i => new InvoiceDto
                {
                    InvoiceId = i.InvoiceId,
                    InvoiceNo = i.InvoiceNo,
                    ProjectId = i.ProjectId,
                    ProjectName = i.Project != null ? i.Project.ProjectName : string.Empty,
                    MilestoneId = i.MilestoneId,
                    MilestoneName = i.Milestone != null ? i.Milestone.MilestoneName : null,
                    Amount = i.Amount,
                    RaisedDate = i.RaisedDate,
                    DueDate = i.DueDate,
                    ReceivedDate = i.ReceivedDate,
                    Status = i.Status,
                    Notes = i.Notes,
                    CreatedBy = i.CreatedBy,
                    CreatorName = i.Creator != null ? i.Creator.Name : null
                })
                .ToListAsync();
        }

        public async Task<InvoiceDto> CreateInvoiceAsync(InvoiceCreateDto request, int creatorId)
        {
            var invoice = new Invoice
            {
                InvoiceNo = request.InvoiceNo,
                ProjectId = request.ProjectId,
                MilestoneId = request.MilestoneId,
                Amount = request.Amount,
                RaisedDate = request.RaisedDate,
                DueDate = request.DueDate,
                Status = request.Status,
                Notes = request.Notes,
                CreatedBy = creatorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            // Automatically create a matching Receivable record
            var receivable = new Receivable
            {
                InvoiceId = invoice.InvoiceId,
                ProjectId = invoice.ProjectId,
                AmountDue = invoice.Amount,
                AmountPaid = 0.00m,
                DueDate = invoice.DueDate,
                DaysOverdue = 0,
                Status = ReceivableStatus.Open,
                Notes = "Automatically created from Invoice " + invoice.InvoiceNo,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Receivables.Add(receivable);
            await _context.SaveChangesAsync();

            var createdInvoice = await _context.Invoices
                .Include(i => i.Project)
                .Include(i => i.Milestone)
                .Include(i => i.Creator)
                .FirstAsync(i => i.InvoiceId == invoice.InvoiceId);

            return new InvoiceDto
            {
                InvoiceId = createdInvoice.InvoiceId,
                InvoiceNo = createdInvoice.InvoiceNo,
                ProjectId = createdInvoice.ProjectId,
                ProjectName = createdInvoice.Project?.ProjectName ?? string.Empty,
                MilestoneId = createdInvoice.MilestoneId,
                MilestoneName = createdInvoice.Milestone?.MilestoneName,
                Amount = createdInvoice.Amount,
                RaisedDate = createdInvoice.RaisedDate,
                DueDate = createdInvoice.DueDate,
                Status = createdInvoice.Status,
                Notes = createdInvoice.Notes,
                CreatedBy = createdInvoice.CreatedBy,
                CreatorName = createdInvoice.Creator?.Name
            };
        }

        public async Task<bool> UpdateInvoiceStatusAsync(int invoiceId, InvoiceStatus status, DateTime? receivedDate)
        {
            var invoice = await _context.Invoices.FindAsync(invoiceId);
            if (invoice == null)
            {
                return false;
            }

            invoice.Status = status;
            if (receivedDate.HasValue)
            {
                invoice.ReceivedDate = receivedDate.Value;
            }
            invoice.UpdatedAt = DateTime.UtcNow;

            // Propagate status update to receivable
            var receivable = await _context.Receivables.FirstOrDefaultAsync(r => r.InvoiceId == invoiceId);
            if (receivable != null)
            {
                if (status == InvoiceStatus.Paid)
                {
                    receivable.AmountPaid = receivable.AmountDue;
                    receivable.Status = ReceivableStatus.Closed;
                }
                else if (status == InvoiceStatus.Partial)
                {
                    receivable.Status = ReceivableStatus.Partial;
                }
                receivable.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        // ============================================================
        // Receivables
        // ============================================================
        public async Task<IEnumerable<ReceivableDto>> GetReceivablesAsync()
        {
            var receivables = await _context.Receivables
                .Include(r => r.Invoice)
                .Include(r => r.Project)
                .ToListAsync();

            // Refresh days overdue on-the-fly
            foreach (var r in receivables)
            {
                if (r.Status != ReceivableStatus.Closed && r.DueDate.HasValue && r.DueDate.Value < DateTime.Today)
                {
                    r.DaysOverdue = (DateTime.Today - r.DueDate.Value).Days;
                }
                else
                {
                    r.DaysOverdue = 0;
                }
            }
            await _context.SaveChangesAsync();

            return receivables.Select(r => new ReceivableDto
            {
                ReceivableId = r.ReceivableId,
                InvoiceId = r.InvoiceId,
                InvoiceNo = r.Invoice?.InvoiceNo ?? string.Empty,
                ProjectId = r.ProjectId,
                ProjectName = r.Project?.ProjectName ?? string.Empty,
                AmountDue = r.AmountDue,
                AmountPaid = r.AmountPaid,
                DueDate = r.DueDate,
                DaysOverdue = r.DaysOverdue,
                Status = r.Status,
                Notes = r.Notes
            });
        }

        public async Task<bool> RecordPaymentAsync(int receivableId, decimal amountPaid)
        {
            var r = await _context.Receivables.FindAsync(receivableId);
            if (r == null)
            {
                return false;
            }

            r.AmountPaid += amountPaid;
            if (r.AmountPaid >= r.AmountDue)
            {
                r.Status = ReceivableStatus.Closed;
            }
            else if (r.AmountPaid > 0)
            {
                r.Status = ReceivableStatus.Partial;
            }
            r.UpdatedAt = DateTime.UtcNow;

            // Sync status back to invoice
            var invoice = await _context.Invoices.FindAsync(r.InvoiceId);
            if (invoice != null)
            {
                if (r.Status == ReceivableStatus.Closed)
                {
                    invoice.Status = InvoiceStatus.Paid;
                    invoice.ReceivedDate = DateTime.UtcNow;
                }
                else
                {
                    invoice.Status = InvoiceStatus.Partial;
                }
                invoice.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        // ============================================================
        // Salaries
        // ============================================================
        public async Task<IEnumerable<SalaryDto>> GetSalariesByMonthAsync(string monthYear)
        {
            return await _context.Salaries
                .Where(s => s.MonthYear == monthYear)
                .Include(s => s.User)
                .Include(s => s.Project)
                .Select(s => new SalaryDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    UserName = s.User != null ? s.User.Name : string.Empty,
                    MonthYear = s.MonthYear,
                    ProjectId = s.ProjectId,
                    ProjectName = s.Project != null ? s.Project.ProjectName : null,
                    Basic = s.Basic,
                    Allowances = s.Allowances,
                    Deductions = s.Deductions,
                    NetSalary = s.NetSalary,
                    Notes = s.Notes
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<SalaryDto>> GetAllSalariesAsync()
        {
            return await _context.Salaries
                .Include(s => s.User)
                .Include(s => s.Project)
                .Select(s => new SalaryDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    UserName = s.User != null ? s.User.Name : string.Empty,
                    MonthYear = s.MonthYear,
                    ProjectId = s.ProjectId,
                    ProjectName = s.Project != null ? s.Project.ProjectName : null,
                    Basic = s.Basic,
                    Allowances = s.Allowances,
                    Deductions = s.Deductions,
                    NetSalary = s.NetSalary,
                    Notes = s.Notes
                })
                .ToListAsync();
        }

        public async Task<SalaryDto> CreateSalaryAsync(SalaryCreateDto request)
        {
            var netSalary = request.Basic + request.Allowances - request.Deductions;
            var salary = new Salary
            {
                UserId = request.UserId,
                MonthYear = request.MonthYear,
                ProjectId = request.ProjectId,
                Basic = request.Basic,
                Allowances = request.Allowances,
                Deductions = request.Deductions,
                NetSalary = netSalary,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Salaries.Add(salary);
            await _context.SaveChangesAsync();

            var createdSalary = await _context.Salaries
                .Include(s => s.User)
                .Include(s => s.Project)
                .FirstAsync(s => s.Id == salary.Id);

            return new SalaryDto
            {
                Id = createdSalary.Id,
                UserId = createdSalary.UserId,
                UserName = createdSalary.User?.Name ?? string.Empty,
                MonthYear = createdSalary.MonthYear,
                ProjectId = createdSalary.ProjectId,
                ProjectName = createdSalary.Project?.ProjectName,
                Basic = createdSalary.Basic,
                Allowances = createdSalary.Allowances,
                Deductions = createdSalary.Deductions,
                NetSalary = createdSalary.NetSalary,
                Notes = createdSalary.Notes
            };
        }

        public async Task<bool> UpdateInvoiceAsync(int invoiceId, InvoiceCreateDto request)
        {
            var invoice = await _context.Invoices.FindAsync(invoiceId);
            if (invoice == null) return false;

            invoice.InvoiceNo = request.InvoiceNo;
            invoice.ProjectId = request.ProjectId;
            invoice.MilestoneId = request.MilestoneId;
            invoice.Amount = request.Amount;
            invoice.RaisedDate = request.RaisedDate;
            invoice.DueDate = request.DueDate;
            invoice.Status = request.Status;
            invoice.Notes = request.Notes;
            invoice.UpdatedAt = DateTime.UtcNow;

            // Sync with receivable
            var receivable = await _context.Receivables.FirstOrDefaultAsync(r => r.InvoiceId == invoiceId);
            if (receivable != null)
            {
                receivable.ProjectId = invoice.ProjectId;
                receivable.AmountDue = invoice.Amount;
                receivable.DueDate = invoice.DueDate;
                receivable.Notes = "Updated from Invoice " + invoice.InvoiceNo;
                receivable.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteInvoiceAsync(int invoiceId)
        {
            var item = await _context.Invoices.FindAsync(invoiceId);
            if (item == null) return false;
            _context.Invoices.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateSalaryAsync(int salaryId, SalaryCreateDto request)
        {
            var salary = await _context.Salaries.FindAsync(salaryId);
            if (salary == null) return false;

            var netSalary = request.Basic + request.Allowances - request.Deductions;

            salary.UserId = request.UserId;
            salary.MonthYear = request.MonthYear;
            salary.ProjectId = request.ProjectId;
            salary.Basic = request.Basic;
            salary.Allowances = request.Allowances;
            salary.Deductions = request.Deductions;
            salary.NetSalary = netSalary;
            salary.Notes = request.Notes;
            salary.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
