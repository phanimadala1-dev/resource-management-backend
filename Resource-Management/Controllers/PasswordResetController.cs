using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resource_Management.DTOs.Management;
using Resource_Management.Interfaces;

namespace Resource_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PasswordResetController : ControllerBase
    {
        private readonly IPasswordResetService _service;

        public PasswordResetController(IPasswordResetService service)
        {
            _service = service;
        }

        [HttpPost("request")]
        [AllowAnonymous]
        public async Task<IActionResult> Submit([FromBody] PasswordResetRequestCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var created = await _service.SubmitRequestAsync(request);
                return Ok(created);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            var list = await _service.GetPendingAsync();
            return Ok(list);
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpPost("{id}/resolve")]
        public async Task<IActionResult> Resolve(int id, [FromBody] PasswordResetActionDto action)
        {
            var resolverId = GetCurrentUserId();
            var success = await _service.ResolveRequestAsync(id, action, resolverId);
            if (!success) return NotFound();
            return NoContent();
        }

        private int GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdStr, out int id) ? id : 1;
        }
    }
}
