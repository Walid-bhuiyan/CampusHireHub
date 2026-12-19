using AutoMapper;
using CampusHireHub.BLL.DTOs.Application;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.BLL.Services.Implementations
{
    public class TaskApplicationService : ITaskApplicationService
    {
        private readonly ITaskApplicationRepository _applicationRepo;
        private readonly ITaskItemRepository _taskRepo;
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;
        private readonly INotificationService _notifications;

        public TaskApplicationService(ITaskApplicationRepository applicationRepo, ITaskItemRepository taskRepo,
            IUserRepository userRepo, IMapper mapper, INotificationService notifications)
        {
            _applicationRepo = applicationRepo;
            _taskRepo = taskRepo;
            _userRepo = userRepo;
            _mapper = mapper;
            _notifications = notifications;
        }

        public async Task<ApplicationDto> ApplyAsync(int userId, CreateApplicationDto dto)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null || user.IsDeleted)
            {
                throw AppException.NotFound("User not found");
            }
            if (user.IsBlocked)
            {
                throw AppException.Forbidden("Blocked users can not apply to tasks");
            }
            if (!user.IsEmailVerified)
            {
                throw AppException.Forbidden("Please verify your email before applying");
            }

            var task = await _taskRepo.GetByIdAsync(dto.TaskId);
            if (task == null)
            {
                throw AppException.NotFound("Task not found");
            }
            if (task.PosterId == userId)
            {
                throw AppException.BadRequest("You can not apply to your own task");
            }
            if (task.Status != "Open")
            {
                throw AppException.BadRequest("This task is not accepting applications anymore");
            }
            if (task.Deadline <= DateTime.UtcNow)
            {
                throw AppException.BadRequest("Deadline of this task is already over");
            }
            if (await _applicationRepo.HasOpenApplicationAsync(task.Id, userId))
            {
                throw AppException.Conflict("You already have an active application for this task");
            }

            var now = DateTime.UtcNow;
            var application = new TaskApplication
            {
                TaskId = task.Id,
                ApplicantId = userId,
                CoverMessage = dto.CoverMessage.Trim(),
                ProposedPrice = dto.ProposedPrice,
                EstimatedDays = dto.EstimatedDays,
                Status = "Pending",
                CreatedAt = now,
                UpdatedAt = now
            };

            await _applicationRepo.AddAsync(application);

            application.Task = task;
            application.Applicant = user;
            await NotifyAsync(task.PosterId, "New application", $"{user.FullName} applied to your task \"{task.Title}\"", application.Id);
            return _mapper.Map<ApplicationDto>(application);
        }

        public async Task<List<ApplicationDto>> GetMyApplicationsAsync(int userId)
        {
            var applications = await _applicationRepo.GetByApplicantAsync(userId);
            return _mapper.Map<List<ApplicationDto>>(applications);
        }

        public async Task<List<ApplicationDto>> GetTaskApplicationsAsync(int userId, int taskId)
        {
            var task = await _taskRepo.GetByIdAsync(taskId);
            if (task == null)
            {
                throw AppException.NotFound("Task not found");
            }
            if (task.PosterId != userId)
            {
                throw AppException.Forbidden("Only the task poster can see all applications of this task");
            }

            var applications = await _applicationRepo.GetByTaskAsync(taskId);
            return _mapper.Map<List<ApplicationDto>>(applications);
        }

        public async Task<ApplicationDto> GetByIdAsync(int userId, int applicationId)
        {
            var application = await GetApplicationAsync(applicationId);

            if (application.ApplicantId != userId && application.Task.PosterId != userId)
            {
                throw AppException.Forbidden("You are not allowed to see this application");
            }

            return _mapper.Map<ApplicationDto>(application);
        }

        public async Task<ApplicationDto> UpdateAsync(int userId, int applicationId, UpdateApplicationDto dto)
        {
            var application = await GetApplicationAsync(applicationId);

            if (application.ApplicantId != userId)
            {
                throw AppException.Forbidden("You can only edit your own application");
            }
            if (application.Status != "Pending")
            {
                throw AppException.BadRequest("Only pending applications can be edited");
            }
            if (application.Task.Status != "Open" || application.Task.IsDeleted)
            {
                throw AppException.BadRequest("This task is not open anymore");
            }

            application.CoverMessage = dto.CoverMessage.Trim();
            application.ProposedPrice = dto.ProposedPrice;
            application.EstimatedDays = dto.EstimatedDays;
            application.UpdatedAt = DateTime.UtcNow;

            await _applicationRepo.UpdateAsync(application);
            return _mapper.Map<ApplicationDto>(application);
        }

        public async Task<ApplicationDto> WithdrawAsync(int userId, int applicationId, string? reason)
        {
            var application = await GetApplicationAsync(applicationId);

            if (application.ApplicantId != userId)
            {
                throw AppException.Forbidden("You can only withdraw your own application");
            }
            if (application.Status == "Accepted")
            {
                throw AppException.BadRequest("This application is already accepted. Abandon the assignment instead");
            }
            if (application.Status != "Pending")
            {
                throw AppException.BadRequest("Only pending applications can be withdrawn");
            }

            application.Status = "Withdrawn";
            application.WithdrawReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
            application.UpdatedAt = DateTime.UtcNow;

            await _applicationRepo.UpdateAsync(application);
            return _mapper.Map<ApplicationDto>(application);
        }

        public async Task<ApplicationDto> RejectAsync(int userId, int applicationId, string reason)
        {
            var application = await GetApplicationAsync(applicationId);

            if (application.Task.PosterId != userId)
            {
                throw AppException.Forbidden("Only the task poster can reject an application");
            }
            if (application.Status != "Pending")
            {
                throw AppException.BadRequest("Only pending applications can be rejected");
            }

            var now = DateTime.UtcNow;
            application.Status = "Rejected";
            application.RejectReason = reason.Trim();
            application.DecidedAt = now;
            application.UpdatedAt = now;

            await _applicationRepo.UpdateAsync(application);
            await NotifyAsync(application.ApplicantId, "Application rejected",
                $"Your application for \"{application.Task.Title}\" was rejected", application.Id);
            return _mapper.Map<ApplicationDto>(application);
        }

        public async Task<AssignmentDto> AcceptAsync(int userId, int applicationId)
        {
            var application = await GetApplicationAsync(applicationId);
            var task = application.Task;

            if (task.PosterId != userId)
            {
                throw AppException.Forbidden("Only the task poster can accept an application");
            }
            if (application.Status != "Pending")
            {
                throw AppException.BadRequest("Only pending applications can be accepted");
            }
            if (task.IsDeleted || task.Status != "Open")
            {
                throw AppException.BadRequest("This task is not open, so no application can be accepted");
            }
            if (task.Deadline <= DateTime.UtcNow)
            {
                throw AppException.BadRequest("Deadline of this task is already over");
            }
            if (application.Applicant.IsDeleted || application.Applicant.IsBlocked)
            {
                throw AppException.BadRequest("This applicant is not available anymore");
            }
            // database can not stop two Accepted rows for one task (no filtered index), so we check here
            if (await _applicationRepo.TaskHasAcceptedApplicationAsync(task.Id))
            {
                throw AppException.Conflict("Another application is already accepted for this task");
            }

            try
            {
                var assignment = await _applicationRepo.AcceptAsync(application);
                await NotifyAsync(application.ApplicantId, "Application accepted",
                    $"You got the task \"{task.Title}\". You can start working now", application.Id);
                return _mapper.Map<AssignmentDto>(assignment);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw AppException.Conflict("This task was changed by someone else. Please refresh and try again");
            }
        }

        // a notification should never break the main action
        private async Task NotifyAsync(int userId, string title, string message, int applicationId)
        {
            try
            {
                await _notifications.CreateAsync(userId, "Application", title, message, "TaskApplication", applicationId);
            }
            catch (Exception)
            {
            }
        }

        private async Task<TaskApplication> GetApplicationAsync(int applicationId)
        {
            var application = await _applicationRepo.GetByIdAsync(applicationId);
            if (application == null)
            {
                throw AppException.NotFound("Application not found");
            }
            return application;
        }
    }
}
