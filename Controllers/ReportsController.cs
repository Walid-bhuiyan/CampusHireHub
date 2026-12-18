using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CampusHireHub.Controllers
{
    [Route("api/reports")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        private int GetCurrentUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int id) || id <= 0)
                throw new UnauthorizedAccessException("Invalid user identity.");

            return id;
        }

        [HttpPost]
        public async Task<IActionResult> CreateReport(
            [FromBody] CreateReportDto dto)
        {
            try
            {
                int reporterId = GetCurrentUserId();

                await _reportService.CreateReportAsync(reporterId, dto);

                return StatusCode(201, new
                {
                    message = "Report submitted successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyReports()
        {
            try
            {
                int reporterId = GetCurrentUserId();

                var reports = await _reportService.GetMyReportsAsync(reporterId);

                return Ok(reports);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }
    }
}
