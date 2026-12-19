using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CampusHireHub.Controllers;

[ApiController]
[Route("api/users")]
public class PublicUsersController : ControllerBase
{
    private readonly IProfileService _profiles;

    public PublicUsersController(IProfileService profiles)
    {
        _profiles = profiles;
    }

    [HttpGet("{id:int}/profile")]
    public async Task<ActionResult<PublicProfileDto>> GetProfile(int id)
    {
        return Ok(await _profiles.GetPublicAsync(id));
    }

    [HttpGet("{id:int}/reviews")]
    public async Task<ActionResult<List<ReviewDto>>> GetReviews(int id)
    {
        return Ok(await _profiles.GetPublicReviewsAsync(id));
    }
}