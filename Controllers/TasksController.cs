using CampusHireHub.BLL.DTOs.Task;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.Guard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusHireHub.Controllers
{
    [Route("api/tasks")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            var task = await _taskService.CreateAsync(User.GetUserId(), dto);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get([FromQuery] TaskSearchDto search)
        {
            var userId = User.Identity?.IsAuthenticated == true ? User.GetUserId() : 0;
            var result = await _taskService.GetAsync(userId, search);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = User.Identity?.IsAuthenticated == true ? User.GetUserId() : 0;
            return Ok(await _taskService.GetByIdAsync(userId, id));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
        {
            return Ok(await _taskService.UpdateAsync(User.GetUserId(), id, dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _taskService.DeleteAsync(User.GetUserId(), id);
            return NoContent();
        }

        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id, [FromBody] CancelTaskDto dto)
        {
            return Ok(await _taskService.CancelAsync(User.GetUserId(), id, dto));
        }

        [HttpPost("{id:int}/repost")]
        public async Task<IActionResult> Repost(int id, [FromBody] RepostTaskDto dto)
        {
            var task = await _taskService.RepostAsync(User.GetUserId(), id, dto);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        [HttpPost("{id:int}/attachments")]
        public async Task<IActionResult> AddAttachment(int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { status = 400, message = "File is empty" });
            }

            using var stream = file.OpenReadStream();
            var dto = await _taskService.AddAttachmentAsync(
                User.GetUserId(), id, file.FileName, stream, file.ContentType, file.Length);

            return CreatedAtAction(nameof(GetAttachment), new { id = id, fileId = dto.Id }, dto);
        }

        [HttpDelete("{id:int}/attachments/{fileId:int}")]
        public async Task<IActionResult> DeleteAttachment(int id, int fileId)
        {
            await _taskService.DeleteAttachmentAsync(User.GetUserId(), id, fileId);
            return NoContent();
        }

        [HttpGet("{id:int}/attachments/{fileId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAttachment(int id, int fileId)
        {
            var attachment = await _taskService.GetAttachmentAsync(id, fileId);
            return File(attachment.Stream, attachment.ContentType, attachment.FileName);
        }

        [HttpGet("my-posted")]
        public async Task<IActionResult> GetMyPosted()
        {
            return Ok(await _taskService.GetMyPostedAsync(User.GetUserId()));
        }

        [HttpGet("my-work")]
        public async Task<IActionResult> GetMyWork()
        {
            return Ok(await _taskService.GetMyWorkAsync(User.GetUserId()));
        }
    }
}
