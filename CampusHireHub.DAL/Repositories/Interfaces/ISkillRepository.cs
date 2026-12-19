using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces;

public interface ISkillRepository
{
    Task<Skill?> GetByNormalizedNameAsync(string name);

    Task<List<Skill>> SearchAsync(string search);

    Task<List<UserSkill>> GetUserSkillsAsync(int userId);

    Task AddSkillAsync(Skill skill);

    Task AddUserSkillAsync(UserSkill userSkill);

    void RemoveUserSkills(List<UserSkill> userSkills);

    Task<Skill?> GetByIdAsync(int id);

    Task<bool> IsUsedAsync(int skillId);

    void RemoveSkill(Skill skill);

    Task SaveChangesAsync();
}