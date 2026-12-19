using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations
{
    public class TaskSkillRepository : ITaskSkillRepository
    {
        private readonly AppDbContext _db;

        public TaskSkillRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<TaskSkill>> GetByTaskAsync(int taskId)
        {
            return await _db.TaskSkills
                .Include(t => t.Skill)
                .Where(t => t.TaskId == taskId)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int taskId, int skillId)
        {
            return await _db.TaskSkills.AnyAsync(t => t.TaskId == taskId && t.SkillId == skillId);
        }

        public async Task AddRangeAsync(List<TaskSkill> taskSkills)
        {
            await _db.TaskSkills.AddRangeAsync(taskSkills);
        }

        public async Task RemoveByTaskAsync(int taskId)
        {
            var skills = await _db.TaskSkills.Where(t => t.TaskId == taskId).ToListAsync();
            if (skills.Count > 0)
            {
                _db.TaskSkills.RemoveRange(skills);
            }
        }

        public async Task<List<int>> GetExistingSkillIdsAsync(List<int> skillIds)
        {
            return await _db.Skills.Where(s => skillIds.Contains(s.Id)).Select(s => s.Id).ToListAsync();
        }
    }
}
