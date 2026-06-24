using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Resource_Management.DTOs.Management;
using Resource_Management.Models.Enums;

namespace Resource_Management.Interfaces
{
    public interface IFinanceService
    {
        // Invoices
        Task<IEnumerable<InvoiceDto>> GetInvoicesByProjectAsync(int projectId);
        Task<InvoiceDto> CreateInvoiceAsync(InvoiceCreateDto request, int creatorId);
        Task<bool> UpdateInvoiceAsync(int invoiceId, InvoiceCreateDto request);
        Task<bool> UpdateInvoiceStatusAsync(int invoiceId, InvoiceStatus status, DateTime? receivedDate);
        Task<bool> DeleteInvoiceAsync(int invoiceId);

        // Receivables
        Task<IEnumerable<ReceivableDto>> GetReceivablesAsync();
        Task<bool> RecordPaymentAsync(int receivableId, decimal amountPaid);

        // Salaries
        Task<IEnumerable<SalaryDto>> GetSalariesByMonthAsync(string monthYear);
        Task<IEnumerable<SalaryDto>> GetAllSalariesAsync();
        Task<SalaryDto> CreateSalaryAsync(SalaryCreateDto request);
        Task<bool> UpdateSalaryAsync(int salaryId, SalaryCreateDto request);
    }
}
