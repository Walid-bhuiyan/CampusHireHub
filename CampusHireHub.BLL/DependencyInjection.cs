using CampusHireHub.DAL;
using CampusHireHub.BLL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CampusHireHub.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDataAccess(connectionString);


        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IAdminActionLogService, AdminActionLogService>();

        return services;
    }
}