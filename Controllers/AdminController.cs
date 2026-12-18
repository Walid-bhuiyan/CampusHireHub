
using Microsoft.AspNetCore.Mvc;
using CampusHireHub.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CampusHireHub.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly IAdminActionLogService _actionLogService;

        public AdminController(
            IAdminService adminService,
            IAdminActionLogService actionLogService)
        {
            _adminService = adminService;
            _actionLogService = actionLogService;
        }

        private bool TryGetAdminId(out int adminId)
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(value, out adminId) && adminId > 0;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var dashboard = await _adminService.GetDashboardAsync();
            return Ok(dashboard);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _adminService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid user ID." });

            var user = await _adminService.GetUserByIdAsync(id);

            if (user == null)
                return NotFound(new { message = "User not found." });

            return Ok(user);
        }

        [HttpPatch("users/{id}/block")]
        public async Task<IActionResult> BlockUser(
            int id,
            [FromBody] BlockUserRequest request)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid user ID." });

            if (request == null)
                return BadRequest(new { message = "Request body is required." });

            if (!TryGetAdminId(out int adminId))
                return Unauthorized();

            try
            {
                var success = await _adminService.BlockUserAsync(
                    id, adminId, request.Reason);

                if (!success)
                    return NotFound(new
                    {
                        message = "User not found or already blocked."
                    });

                return Ok(new { message = "User blocked successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPatch("users/{id}/unblock")]
        public async Task<IActionResult> UnblockUser(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid user ID." });

            if (!TryGetAdminId(out int adminId))
                return Unauthorized();

            try
            {
                var success = await _adminService.UnblockUserAsync(id, adminId);

                if (!success)
                    return NotFound(new
                    {
                        message = "User not found or not blocked."
                    });

                return Ok(new { message = "User unblocked successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpGet("logs")]
        public async Task<IActionResult> GetAdminLogs()
        {
            var logs = await _actionLogService.GetAllLogsAsync();
            return Ok(logs);
        }
    }

    public class BlockUserRequest
    {
        public string Reason { get; set; } = string.Empty;
    }
}
