using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CampusHireHub.BLL.Services.Implementations
{
    public class TaskExpiryJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TaskExpiryJob> _logger;

        public TaskExpiryJob(IServiceScopeFactory scopeFactory, ILogger<TaskExpiryJob> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var now = DateTime.UtcNow;
                    var expiredTasks = await db.TaskItems
                        .Where(t => t.Status == "Open" && t.Deadline <= now && !t.IsDeleted)
                        .ToListAsync(stoppingToken);

                    foreach (var task in expiredTasks)
                    {
                        task.Status = "Expired";
                        task.UpdatedAt = now;

                        var applications = await db.TaskApplications
                            .Where(a => a.TaskId == task.Id && a.Status == "Pending")
                            .ToListAsync(stoppingToken);

                        foreach (var app in applications)
                        {
                            app.Status = "Rejected";
                            app.RejectReason = "Task deadline expired";
                            app.DecidedAt = now;
                            app.UpdatedAt = now;
                        }

                        await db.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while expiring tasks");
                }
            }
        }
    }
}
