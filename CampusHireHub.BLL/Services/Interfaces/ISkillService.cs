using CampusHireHub.BLL.DTOs;

namespace CampusHireHub.BLL.Services.Interfaces;

public interface ISkillService
{
    Task<List<SkillResponseDto>> SearchAsync(string? search);
    Task<List<SkillResponseDto>> SetAsync(int userId, SetSkillsDto dto);
}