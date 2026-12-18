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
    }
}