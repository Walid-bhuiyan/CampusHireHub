using AutoMapper;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;

namespace CampusHireHub.BLL.Services.Implementations;

public class SkillService : ISkillService
{
    private readonly ISkillRepository _skills;
    private readonly IProfileRepository _profiles;
    private readonly IMapper _mapper;

    public SkillService(ISkillRepository skills, IProfileRepository profiles, IMapper mapper)
    {
        _skills = skills;
        _profiles = profiles;
        _mapper = mapper;
    }

    public async Task<List<SkillResponseDto>> SearchAsync(string? search)
    {
        var skills = await _skills.SearchAsync(search?.Trim() ?? string.Empty);
        return _mapper.Map<List<SkillResponseDto>>(skills);
    }

    public async Task<List<SkillResponseDto>> SetAsync(int userId, SetSkillsDto dto)
    {
        if (await _profiles.GetByUserIdAsync(userId) == null)
            throw AppException.NotFound("Profile not found");
        if (dto.Skills == null || dto.Skills.Any(s => string.IsNullOrWhiteSpace(s) || s.Trim().Length > 50))
            throw AppException.BadRequest("Skill names must contain 1 to 50 characters");

        var names = dto.Skills.Select(s => s.Trim())
            .GroupBy(s => s.ToLower()).Select(g => g.First()).ToList();
        var current = await _skills.GetUserSkillsAsync(userId);
        var selected = new List<Skill>();
        foreach (var name in names)
        {
            var skill = await _skills.GetByNormalizedNameAsync(name);
            if (skill == null)
            {
                skill = new Skill { Name = name, CreatedAt = DateTime.UtcNow };
                await _skills.AddSkillAsync(skill);
            }
            selected.Add(skill);
        }

        var selectedIds = selected.Where(s => s.Id != 0).Select(s => s.Id).ToHashSet();
        _skills.RemoveUserSkills(current.Where(s => !selectedIds.Contains(s.SkillId)).ToList());
        var currentIds = current.Select(s => s.SkillId).ToHashSet();
        foreach (var skill in selected)
        {
            if (skill.Id == 0 || !currentIds.Contains(skill.Id))
                await _skills.AddUserSkillAsync(new UserSkill { UserId = userId, Skill = skill });
        }
        await _skills.SaveChangesAsync();
        return _mapper.Map<List<SkillResponseDto>>(selected);
    }
}