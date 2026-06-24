using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resource_Management.DTOs.Management;
using Resource_Management.Interfaces;

namespace Resource_Management.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationsController(INotificationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetMine([FromQuery] bool? unreadOnly)
        {
            var userId = GetCurrentUserId();
            var list = await _service.GetUserNotificationsAsync(userId, unreadOnly);
            return Ok(list);
        }

        [Authorize(Roles = "admin,team_lead")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] NotificationCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _service.CreateAsync(request);
            return Ok(created);
        }

        [HttpPost("{id}/read")]
        public async Task<IActionResult> MarkRead(int id)
        {
            var success = await _service.MarkReadAsync(id, GetCurrentUserId());
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpPost("read-all")]
        public async Task<IActionResult> MarkAllRead()
        {
            await _service.MarkAllReadAsync(GetCurrentUserId());
            return NoContent();
        }

        private int GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdStr, out int id) ? id : 1;
        }
    }
}
