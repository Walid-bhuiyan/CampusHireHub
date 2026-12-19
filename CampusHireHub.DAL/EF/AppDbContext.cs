
using CampusHireHub.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<OtpCode> OtpCodes { get; set; }
        public DbSet<TaskApplication> TaskApplications { get; set; }
        public DbSet<TaskAssignment> TaskAssignments { get; set; }

        // Member 4 - Admin, Notification and Report
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<AdminActionLog> AdminActionLogs { get; set; }

        // Member 3 - Profile and Skill
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<UserSkill> UserSkills { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<SubmissionFile> SubmissionFiles { get; set; }
        public DbSet<SubmissionLink> SubmissionLinks { get; set; }
        public DbSet<Review> Reviews { get; set; }

        public DbSet<Category> Categories { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }

        // Member 2 - Task and Category
        public DbSet<TaskSkill> TaskSkills { get; set; }
        public DbSet<TaskAttachment> TaskAttachments { get; set; }

    }
}
