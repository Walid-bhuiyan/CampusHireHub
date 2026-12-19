using CampusHireHub.DAL.Repositories.Interfaces;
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
                    var taskRepo = scope.ServiceProvider.GetRequiredService<ITaskItemRepository>();

                    int count = await taskRepo.ExpireOverdueAsync();
                    if (count > 0)
                    {
                        _logger.LogInformation("{Count} task(s) marked as Expired", count);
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
