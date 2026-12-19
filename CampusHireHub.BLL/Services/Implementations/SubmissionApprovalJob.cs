using CampusHireHub.BLL.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CampusHireHub.BLL.Services.Implementations;

public class SubmissionApprovalJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<SubmissionApprovalJob> _logger;

    public SubmissionApprovalJob(IServiceScopeFactory scopes, ILogger<SubmissionApprovalJob> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<ISubmissionService>();
                await service.AutoApproveDueAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Automatic submission approval failed");
            }

            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}