using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CampusHireHub.Controllers
{
    [Route("api/admin/reports")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public AdminReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        private int GetCurrentAdminId()
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(adminId, out int id) || id <= 0)
                throw new UnauthorizedAccessException("Invalid admin identity.");

            return id;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReports()
        {
            var reports = await _reportService.GetAllReportsAsync();
            return Ok(reports);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid report ID." });

            var report = await _reportService.GetReportByIdAsync(id);

            if (report == null)
                return NotFound(new { message = "Report not found." });

            return Ok(report);
        }

        [HttpPatch("{id}/resolve")]
        public async Task<IActionResult> ResolveReport(
            int id,
            [FromBody] ResolveReportDto dto)
        {
            try
            {
                int adminId = GetCurrentAdminId();

                bool resolved = await _reportService.ResolveReportAsync(
                    id, adminId, dto);

                if (!resolved)
                    return NotFound(new
                    {
                        message = "Report not found or already resolved."
                    });

                return Ok(new
                {
                    message = "Report resolved successfully."
                });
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
    }
}
