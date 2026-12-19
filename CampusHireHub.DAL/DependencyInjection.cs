using CampusHireHub.DAL.EF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CampusHireHub.DAL.Repositories.Interfaces;
using CampusHireHub.DAL.Repositories.Implementations;

namespace CampusHireHub.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IOtpCodeRepository, OtpCodeRepository>();
        services.AddScoped<ITaskItemRepository, TaskItemRepository>();
        services.AddScoped<ITaskApplicationRepository, TaskApplicationRepository>();
        services.AddScoped<ITaskAssignmentRepository, TaskAssignmentRepository>();
        return services;
    }
}
