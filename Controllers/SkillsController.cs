using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CampusHireHub.Controllers;

[ApiController]
[Route("api/skills")]
public class SkillsController : ControllerBase
{
    private readonly ISkillService _skills;

    public SkillsController(ISkillService skills)
    {
        _skills = skills;
    }

    [HttpGet]
    public async Task<ActionResult<List<SkillResponseDto>>> Search([FromQuery] string? search)
    {
        return Ok(await _skills.SearchAsync(search));
    }
}