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
    public class EmployeeSpaceController : ControllerBase
    {
        private readonly IEmployeeSpaceService _service;

        public EmployeeSpaceController(IEmployeeSpaceService service)
        {
            _service = service;
        }

        [HttpGet("feed")]
        public async Task<IActionResult> GetFeed()
        {
            var feed = await _service.GetFeedAsync();
            return Ok(feed);
        }

        [HttpPost("posts")]
        public async Task<IActionResult> SavePost([FromBody] EsPostCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var authorId = GetCurrentUserId();
            var post = await _service.SavePostAsync(request, authorId);
            return Ok(post);
        }

        [HttpDelete("posts/{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            var success = await _service.DeletePostAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpPost("posts/{postId}/reactions")]
        public async Task<IActionResult> ToggleReaction(int postId, [FromQuery] string reaction = "like")
        {
            var userId = GetCurrentUserId();
            await _service.ToggleReactionAsync(postId, userId, reaction);
            return NoContent();
        }

        [HttpPost("recognitions")]
        public async Task<IActionResult> SaveRecognition([FromBody] EsRecognitionCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var giverId = GetCurrentUserId();
            var rec = await _service.SaveRecognitionAsync(request, giverId);
            return Ok(rec);
        }

        [HttpPost("gallery/albums")]
        public async Task<IActionResult> SaveAlbum([FromBody] EsGalleryAlbumCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var album = await _service.SaveAlbumAsync(request, GetCurrentUserId());
            return Ok(album);
        }

        [HttpPost("gallery/photos")]
        public async Task<IActionResult> AddPhoto([FromBody] EsGalleryPhotoCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var photo = await _service.AddPhotoAsync(request, GetCurrentUserId());
            return Ok(photo);
        }

        [HttpDelete("gallery/albums/{id}")]
        public async Task<IActionResult> DeleteAlbum(int id)
        {
            if (!await _service.DeleteAlbumAsync(id)) return NotFound();
            return NoContent();
        }

        [HttpDelete("gallery/photos/{id}")]
        public async Task<IActionResult> DeletePhoto(int id)
        {
            if (!await _service.DeletePhotoAsync(id)) return NotFound();
            return NoContent();
        }

        private int GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdStr, out int id) ? id : 1;
        }
    }
}
