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
    public class FinanceController : ControllerBase
    {
        private readonly IFinanceService _financeService;

        public FinanceController(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        // ============================================================
        // Invoices
        // ============================================================
        [HttpGet("project/{projectId}/invoices")]
        public async Task<IActionResult> GetProjectInvoices(int projectId)
        {
            var invoices = await _financeService.GetInvoicesByProjectAsync(projectId);
            return Ok(invoices);
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpPost("invoices")]
        public async Task<IActionResult> SaveInvoice([FromBody] InvoiceCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.InvoiceId.HasValue && request.InvoiceId.Value > 0)
            {
                var success = await _financeService.UpdateInvoiceAsync(request.InvoiceId.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Invoice not found for update" });
                }
                return Ok(new { message = "Invoice updated successfully" });
            }
            else
            {
                int userId = GetCurrentUserId();
                var created = await _financeService.CreateInvoiceAsync(request, userId);
                return Ok(created);
            }
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpPost("invoices/{invoiceId}/status")]
        public async Task<IActionResult> UpdateInvoiceStatus(int invoiceId, [FromQuery] InvoiceStatus status, [FromQuery] DateTime? receivedDate)
        {
            var success = await _financeService.UpdateInvoiceStatusAsync(invoiceId, status, receivedDate);
            if (!success)
            {
                return NotFound(new { message = "Invoice not found" });
            }
            return NoContent();
        }

        // ============================================================
        // Receivables
        // ============================================================
        [Authorize(Roles = "admin,team_lead")]
        [HttpGet("receivables")]
        public async Task<IActionResult> GetReceivables()
        {
            var receivables = await _financeService.GetReceivablesAsync();
            return Ok(receivables);
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpPost("receivables/{receivableId}/payment")]
        public async Task<IActionResult> RecordPayment(int receivableId, [FromQuery] decimal amountPaid)
        {
            if (amountPaid <= 0)
            {
                return BadRequest(new { message = "Payment amount must be greater than zero" });
            }
            var success = await _financeService.RecordPaymentAsync(receivableId, amountPaid);
            if (!success)
            {
                return NotFound(new { message = "Receivable record not found" });
            }
            return Ok(new { message = "Payment of " + amountPaid + " recorded successfully" });
        }

        // ============================================================
        // Salaries
        // ============================================================
        [Authorize(Roles = "admin")]
        [HttpGet("salaries/{monthYear}")]
        public async Task<IActionResult> GetSalaries(string monthYear)
        {
            // e.g. "2026-06"
            if (string.IsNullOrWhiteSpace(monthYear) || monthYear.Length != 7 || monthYear[4] != '-')
            {
                return BadRequest(new { message = "MonthYear must be in 'YYYY-MM' format" });
            }
            var salaries = await _financeService.GetSalariesByMonthAsync(monthYear);
            return Ok(salaries);
        }

        [Authorize(Roles = "admin")]
        [HttpPost("salaries")]
        public async Task<IActionResult> SaveSalary([FromBody] SalaryCreateDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                var success = await _financeService.UpdateSalaryAsync(request.Id.Value, request);
                if (!success)
                {
                    return NotFound(new { message = "Salary record not found for update" });
                }
                return Ok(new { message = "Salary record updated successfully" });
            }
            else
            {
                var created = await _financeService.CreateSalaryAsync(request);
                return Ok(created);
            }
        }

        [Authorize(Roles = "admin")]
        [HttpGet("salaries")]
        public async Task<IActionResult> GetAllSalaries()
        {
            var salaries = await _financeService.GetAllSalariesAsync();
            return Ok(salaries);
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpDelete("invoices/{id}")]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            var success = await _financeService.DeleteInvoiceAsync(id);
            if (!success)
            {
                return NotFound(new { message = "Invoice not found" });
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
