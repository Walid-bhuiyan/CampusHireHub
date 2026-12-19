using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces
{
    public interface ITaskSkillRepository
    {
        Task<List<TaskSkill>> GetByTaskAsync(int taskId);
        Task<bool> ExistsAsync(int taskId, int skillId);
        Task AddRangeAsync(List<TaskSkill> taskSkills);
        Task RemoveByTaskAsync(int taskId);
        Task<List<int>> GetExistingSkillIdsAsync(List<int> skillIds);
    }
}
