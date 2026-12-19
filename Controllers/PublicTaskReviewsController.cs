using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CampusHireHub.Controllers;

[ApiController]
[Route("api/tasks/{taskId:int}/reviews")]
public class PublicTaskReviewsController : ControllerBase
{
    private readonly IReviewService _reviews;

    public PublicTaskReviewsController(IReviewService reviews)
    {
        _reviews = reviews;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReviewDto>>> Get(int taskId)
    {
        return Ok(await _reviews.GetPublicByTaskAsync(taskId));
    }
}