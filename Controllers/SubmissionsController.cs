using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.Guard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusHireHub.Controllers
{
    [ApiController]
    [Authorize]
    public class SubmissionsController : ControllerBase
    {
        private readonly ISubmissionService _submissionService;

        public SubmissionsController(ISubmissionService submissionService)
        {
            _submissionService = submissionService;
        }

        // multipart/form-data: note, links (repeat the key), files (repeat the key)
        [HttpPost("api/tasks/{taskId:int}/submissions")]
        public async Task<IActionResult> Submit(int taskId, [FromForm] string note,
            [FromForm] List<string>? links, [FromForm] List<IFormFile>? files)
        {
            var uploads = new List<UploadFileDto>();
            try
            {
                foreach (var file in files ?? new List<IFormFile>())
                {
                    uploads.Add(new UploadFileDto
                    {
                        FileName = file.FileName,
                        ContentType = file.ContentType,
                        Size = file.Length,
                        Content = file.OpenReadStream()
                    });
                }

                var submission = await _submissionService.CreateAsync(User.GetUserId(), taskId, note ?? "",
                    uploads, links ?? new List<string>());
                return StatusCode(StatusCodes.Status201Created, submission);
            }
            finally
            {
                foreach (var upload in uploads)
                {
                    upload.Content.Dispose();
                }
            }
        }

        [HttpGet("api/tasks/{taskId:int}/submissions")]
        public async Task<IActionResult> GetHistory(int taskId)
        {
            return Ok(await _submissionService.GetHistoryAsync(User.GetUserId(), User.IsInRole("Admin"), taskId));
        }

        [HttpGet("api/submissions/{id:int}/files/{fileId:int}")]
        public async Task<IActionResult> DownloadFile(int id, int fileId)
        {
            var file = await _submissionService.GetFileAsync(User.GetUserId(), User.IsInRole("Admin"), id, fileId);
            return File(file.Stream, file.ContentType, file.FileName);
        }

        [HttpPatch("api/submissions/{id:int}/request-revision")]
        public async Task<IActionResult> RequestRevision(int id, [FromBody] RevisionRequestDto dto)
        {
            return Ok(await _submissionService.RequestRevisionAsync(User.GetUserId(), id, dto.Reason));
        }

        [HttpPatch("api/submissions/{id:int}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            return Ok(await _submissionService.ApproveAsync(User.GetUserId(), id));
        }
    }
}
