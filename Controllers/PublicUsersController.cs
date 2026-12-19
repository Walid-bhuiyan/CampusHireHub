using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.Guard;
using Microsoft.AspNetCore.Authorization;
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

    [HttpGet("{id:int}/picture")]
    public async Task<IActionResult> GetPicture(int id)
    {
        var picture = await _profiles.GetPictureAsync(id);
        return File(picture.Stream, picture.ContentType);
    }

    // deactivate my account (soft delete), password is asked again for safety
    [Authorize]
    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMe([FromBody] DeleteAccountDto dto)
    {
        await _profiles.DeactivateAccountAsync(User.GetUserId(), dto.Password);
        return NoContent();
    }
}
