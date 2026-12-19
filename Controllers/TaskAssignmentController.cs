using CampusHireHub.BLL.DTOs.Application;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.Guard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusHireHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskAssignmentController : ControllerBase
    {
        private readonly ITaskAssignmentService _assignmentService;

        public TaskAssignmentController(ITaskAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        // tasks I am working on
        [HttpGet("my")]
        public async Task<IActionResult> GetMyAssignments()
        {
            var assignments = await _assignmentService.GetMyAssignmentsAsync(User.GetUserId());
            return Ok(assignments);
        }

        // assignments on tasks I posted
        [HttpGet("posted")]
        public async Task<IActionResult> GetPostedAssignments()
        {
            var assignments = await _assignmentService.GetPostedAssignmentsAsync(User.GetUserId());
            return Ok(assignments);
        }

        [HttpGet("task/{taskId:int}")]
        public async Task<IActionResult> GetTaskAssignments(int taskId)
        {
            var assignments = await _assignmentService.GetTaskAssignmentsAsync(User.GetUserId(), taskId);
            return Ok(assignments);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var assignment = await _assignmentService.GetByIdAsync(User.GetUserId(), id);
            return Ok(assignment);
        }

        [HttpPatch("{id:int}/abandon")]
        public async Task<IActionResult> Abandon(int id, [FromBody] ReasonDto dto)
        {
            var assignment = await _assignmentService.AbandonAsync(User.GetUserId(), id, dto.Reason);
            return Ok(assignment);
        }

        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id, [FromBody] RequiredReasonDto dto)
        {
            var assignment = await _assignmentService.CancelAsync(User.GetUserId(), id, dto.Reason);
            return Ok(assignment);
        }
    }
}
