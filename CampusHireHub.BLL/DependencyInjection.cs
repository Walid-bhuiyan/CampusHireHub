using CampusHireHub.DAL;
using Microsoft.Extensions.DependencyInjection;

namespace CampusHireHub.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
    {
        services.AddDataAccess(connectionString);
        return services;
    }
}
