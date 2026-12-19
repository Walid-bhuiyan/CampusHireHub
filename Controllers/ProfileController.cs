using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.Guard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusHireHub.Controllers
{
    [Route("api/profile/me")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;
        private readonly ISkillService _skillService;

        public ProfileController(IProfileService profileService, ISkillService skillService)
        {
            _profileService = profileService;
            _skillService = skillService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyProfile()
        {
            return Ok(await _profileService.GetAsync(User.GetUserId()));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateProfileDto dto)
        {
            return Ok(await _profileService.UpdateAsync(User.GetUserId(), dto));
        }

        [HttpPost("picture")]
        public async Task<IActionResult> UploadPicture(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { status = 400, message = "Picture file is required" });
            }

            using var stream = file.OpenReadStream();
            var upload = new UploadFileDto
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                Size = file.Length,
                Content = stream
            };
            return Ok(await _profileService.UploadPictureAsync(User.GetUserId(), upload));
        }

        [HttpDelete("picture")]
        public async Task<IActionResult> DeletePicture()
        {
            await _profileService.DeletePictureAsync(User.GetUserId());
            return NoContent();
        }

        [HttpPut("skills")]
        public async Task<IActionResult> SetSkills([FromBody] SetSkillsDto dto)
        {
            return Ok(await _skillService.SetAsync(User.GetUserId(), dto));
        }
    }
}
