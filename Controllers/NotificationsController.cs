using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CampusHireHub.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CampusHireHub.Controllers
{
    [Route("api/notifications")]
    [ApiController]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        private int GetCurrentUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int id) || id <= 0)
                throw new UnauthorizedAccessException("Invalid user identity.");

            return id;
        }

        // GET: api/notifications?page=1&pageSize=10&onlyUnread=false
        [HttpGet]
        public async Task<IActionResult> GetMyNotifications(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool onlyUnread = false)
        {
            var userId = GetCurrentUserId();

            var notifications =
                await _notificationService.GetMyNotificationsAsync(
                    userId, page, pageSize, onlyUnread);

            return Ok(notifications);
        }

        // GET: api/notifications/unread-count
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = GetCurrentUserId();

            var count =
                await _notificationService.GetUnreadCountAsync(userId);

            return Ok(count);
        }

        // PATCH: api/notifications/{id}/read
        [HttpPatch("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userId = GetCurrentUserId();

            var success =
                await _notificationService.MarkAsReadAsync(id, userId);

            if (!success)
                return NotFound(new { message = "Notification not found." });

            return Ok(new { message = "Notification marked as read." });
        }

        // PATCH: api/notifications/read-all
        [HttpPatch("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = GetCurrentUserId();

            var count =
                await _notificationService.MarkAllAsReadAsync(userId);

            return Ok(new
            {
                message = "All notifications marked as read.",
                updatedCount = count
            });
        }

        // DELETE: api/notifications/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();

            var success =
                await _notificationService.DeleteAsync(id, userId);

            if (!success)
                return NotFound(new { message = "Notification not found." });

            return Ok(new { message = "Notification deleted successfully." });
        }
    }
}
