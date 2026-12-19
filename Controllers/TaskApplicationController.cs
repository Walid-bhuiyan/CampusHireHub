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
    public class TaskApplicationController : ControllerBase
    {
        private readonly ITaskApplicationService _applicationService;

        public TaskApplicationController(ITaskApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpPost]
        public async Task<IActionResult> Apply([FromBody] CreateApplicationDto dto)
        {
            var application = await _applicationService.ApplyAsync(User.GetUserId(), dto);
            return CreatedAtAction(nameof(GetById), new { id = application.Id }, application);
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyApplications()
        {
            var applications = await _applicationService.GetMyApplicationsAsync(User.GetUserId());
            return Ok(applications);
        }

        [HttpGet("task/{taskId:int}")]
        public async Task<IActionResult> GetTaskApplications(int taskId)
        {
            var applications = await _applicationService.GetTaskApplicationsAsync(User.GetUserId(), taskId);
            return Ok(applications);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var application = await _applicationService.GetByIdAsync(User.GetUserId(), id);
            return Ok(application);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateApplicationDto dto)
        {
            var application = await _applicationService.UpdateAsync(User.GetUserId(), id, dto);
            return Ok(application);
        }

        [HttpPatch("{id:int}/withdraw")]
        public async Task<IActionResult> Withdraw(int id, [FromBody] ReasonDto dto)
        {
            var application = await _applicationService.WithdrawAsync(User.GetUserId(), id, dto.Reason);
            return Ok(application);
        }

        [HttpPatch("{id:int}/reject")]
        public async Task<IActionResult> Reject(int id, [FromBody] RequiredReasonDto dto)
        {
            var application = await _applicationService.RejectAsync(User.GetUserId(), id, dto.Reason);
            return Ok(application);
        }

        [HttpPatch("{id:int}/accept")]
        public async Task<IActionResult> Accept(int id)
        {
            var assignment = await _applicationService.AcceptAsync(User.GetUserId(), id);
            return Ok(assignment);
        }
    }
}
