using CampusHireHub.BLL.Mapper;
using CampusHireHub.BLL.Services.Implementations;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL;
using Microsoft.Extensions.DependencyInjection;

namespace CampusHireHub.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
    {
        services.AddDataAccess(connectionString);

        services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITaskApplicationService, TaskApplicationService>();
        services.AddScoped<ITaskAssignmentService, TaskAssignmentService>();
        return services;
    }
}
