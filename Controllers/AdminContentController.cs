using CampusHireHub.BLL.DTOs.Admin;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.Guard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusHireHub.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminContentController : ControllerBase
    {
        private readonly IAdminContentService _contentService;

        public AdminContentController(IAdminContentService contentService)
        {
            _contentService = contentService;
        }

        [HttpGet("tasks")]
        public async Task<IActionResult> GetTasks([FromQuery] string? status)
        {
            return Ok(await _contentService.GetTasksAsync(status));
        }

        [HttpPatch("tasks/{id:int}/cancel")]
        public async Task<IActionResult> CancelTask(int id, [FromBody] AdminReasonDto dto)
        {
            await _contentService.CancelTaskAsync(User.GetUserId(), id, dto.Reason);
            return Ok(new { message = "Task cancelled" });
        }

        [HttpDelete("tasks/{id:int}")]
        public async Task<IActionResult> DeleteTask(int id, [FromBody] AdminReasonDto dto)
        {
            await _contentService.DeleteTaskAsync(User.GetUserId(), id, dto.Reason);
            return NoContent();
        }

        [HttpPatch("reviews/{id:int}/hide")]
        public async Task<IActionResult> HideReview(int id)
        {
            await _contentService.SetReviewHiddenAsync(User.GetUserId(), id, true);
            return Ok(new { message = "Review hidden" });
        }

        [HttpPatch("reviews/{id:int}/unhide")]
        public async Task<IActionResult> UnhideReview(int id)
        {
            await _contentService.SetReviewHiddenAsync(User.GetUserId(), id, false);
            return Ok(new { message = "Review is visible again" });
        }

        [HttpDelete("skills/{id:int}")]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            await _contentService.DeleteSkillAsync(User.GetUserId(), id);
            return NoContent();
        }
    }
}
