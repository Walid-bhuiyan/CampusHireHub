using CampusHireHub.BLL.Mapper;
using CampusHireHub.BLL.Services.Implementations;
using CampusHireHub.BLL.Services.Interfaces;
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

        services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITaskApplicationService, TaskApplicationService>();
        services.AddScoped<ITaskAssignmentService, TaskAssignmentService>();

        // Member 2 - Task and Category
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddHostedService<TaskExpiryJob>();

        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IAdminActionLogService, AdminActionLogService>();
        services.AddScoped<IAdminContentService, AdminContentService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<ISkillService, SkillService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<ISubmissionService, SubmissionService>();
        services.AddHostedService<SubmissionApprovalJob>();

        return services;
    }
}