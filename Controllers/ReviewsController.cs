using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.Guard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusHireHub.Controllers
{
    [ApiController]
    [Authorize]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpPost("api/tasks/{taskId:int}/reviews")]
        public async Task<IActionResult> Create(int taskId, [FromBody] ReviewInputDto dto)
        {
            var review = await _reviewService.CreateAsync(User.GetUserId(), taskId, dto);
            return StatusCode(StatusCodes.Status201Created, review);
        }

        [HttpPut("api/reviews/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ReviewInputDto dto)
        {
            return Ok(await _reviewService.UpdateAsync(User.GetUserId(), id, dto));
        }
    }
}
