using AutoMapper;
using CampusHireHub.BLL.DTOs.Application;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.BLL.Services.Implementations
{
    public class TaskAssignmentService : ITaskAssignmentService
    {
        private readonly ITaskAssignmentRepository _assignmentRepo;
        private readonly ITaskItemRepository _taskRepo;
        private readonly IMapper _mapper;

        public TaskAssignmentService(ITaskAssignmentRepository assignmentRepo, ITaskItemRepository taskRepo, IMapper mapper)
        {
            _assignmentRepo = assignmentRepo;
            _taskRepo = taskRepo;
            _mapper = mapper;
        }

        public async Task<List<AssignmentDto>> GetMyAssignmentsAsync(int userId)
        {
            var assignments = await _assignmentRepo.GetByWorkerAsync(userId);
            return _mapper.Map<List<AssignmentDto>>(assignments);
        }

        public async Task<List<AssignmentDto>> GetPostedAssignmentsAsync(int userId)
        {
            var assignments = await _assignmentRepo.GetByPosterAsync(userId);
            return _mapper.Map<List<AssignmentDto>>(assignments);
        }

        public async Task<List<AssignmentDto>> GetTaskAssignmentsAsync(int userId, int taskId)
        {
            var task = await _taskRepo.GetByIdAsync(taskId);
            if (task == null)
            {
                throw AppException.NotFound("Task not found");
            }

            var assignments = await _assignmentRepo.GetByTaskAsync(taskId);

            // poster sees all, a worker only sees his own
            if (task.PosterId != userId)
            {
                assignments = assignments.Where(a => a.WorkerId == userId).ToList();
                if (assignments.Count == 0)
                {
                    throw AppException.Forbidden("You are not allowed to see assignments of this task");
                }
            }

            return _mapper.Map<List<AssignmentDto>>(assignments);
        }

        public async Task<AssignmentDto> GetByIdAsync(int userId, int assignmentId)
        {
            var assignment = await GetAssignmentAsync(assignmentId);

            if (assignment.WorkerId != userId && assignment.Task.PosterId != userId)
            {
                throw AppException.Forbidden("You are not allowed to see this assignment");
            }

            return _mapper.Map<AssignmentDto>(assignment);
        }

        public async Task<AssignmentDto> AbandonAsync(int userId, int assignmentId, string? reason)
        {
            var assignment = await GetAssignmentAsync(assignmentId);

            if (assignment.WorkerId != userId)
            {
                throw AppException.Forbidden("Only the assigned worker can abandon this task");
            }
            CheckCanEnd(assignment);

            string note = string.IsNullOrWhiteSpace(reason) ? "Abandoned by worker" : reason.Trim();
            await EndAsync(assignment, "Abandoned", note);

            return _mapper.Map<AssignmentDto>(assignment);
        }

        public async Task<AssignmentDto> CancelAsync(int userId, int assignmentId, string reason)
        {
            var assignment = await GetAssignmentAsync(assignmentId);

            if (assignment.Task.PosterId != userId)
            {
                throw AppException.Forbidden("Only the task poster can cancel this assignment");
            }
            CheckCanEnd(assignment);

            await EndAsync(assignment, "Cancelled", reason.Trim());

            return _mapper.Map<AssignmentDto>(assignment);
        }

        private static void CheckCanEnd(TaskAssignment assignment)
        {
            if (assignment.Status != "Active")
            {
                throw AppException.BadRequest("This assignment is already " + assignment.Status.ToLower());
            }
            // once work is submitted it has to be reviewed first
            if (assignment.Task.Status != "InProgress")
            {
                throw AppException.BadRequest("Assignment can only be ended while the task is in progress");
            }
        }

        private async Task EndAsync(TaskAssignment assignment, string status, string note)
        {
            try
            {
                await _assignmentRepo.EndAsync(assignment, status, note);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw AppException.Conflict("This task was changed by someone else. Please refresh and try again");
            }
        }

        private async Task<TaskAssignment> GetAssignmentAsync(int assignmentId)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(assignmentId);
            if (assignment == null)
            {
                throw AppException.NotFound("Assignment not found");
            }
            return assignment;
        }
    }
}
