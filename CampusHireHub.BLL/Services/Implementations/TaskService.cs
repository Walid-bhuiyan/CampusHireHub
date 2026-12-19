using AutoMapper;
using CampusHireHub.BLL.DTOs.Task;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.BLL.Services.Implementations
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _db;
        private readonly ITaskItemRepository _taskRepo;
        private readonly ITaskSkillRepository _taskSkillRepo;
        private readonly ITaskAttachmentRepository _attachmentRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly ITaskApplicationRepository _applicationRepo;
        private readonly ITaskAssignmentRepository _assignmentRepo;
        private readonly IUserRepository _userRepo;
        private readonly IFileStorageService _fileStorage;
        private readonly IMapper _mapper;

        public TaskService(AppDbContext db, ITaskItemRepository taskRepo, ITaskSkillRepository taskSkillRepo,
            ITaskAttachmentRepository attachmentRepo, ICategoryRepository categoryRepo,
            ITaskApplicationRepository applicationRepo, ITaskAssignmentRepository assignmentRepo,
            IUserRepository userRepo, IFileStorageService fileStorage, IMapper mapper)
        {
            _db = db;
            _taskRepo = taskRepo;
            _taskSkillRepo = taskSkillRepo;
            _attachmentRepo = attachmentRepo;
            _categoryRepo = categoryRepo;
            _applicationRepo = applicationRepo;
            _assignmentRepo = assignmentRepo;
            _userRepo = userRepo;
            _fileStorage = fileStorage;
            _mapper = mapper;
        }

        public async Task<TaskDto> CreateAsync(int userId, CreateTaskDto dto)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null || user.IsDeleted)
            {
                throw AppException.NotFound("User not found");
            }
            if (user.IsBlocked)
            {
                throw AppException.Forbidden("Blocked users can not post tasks");
            }
            if (!user.IsEmailVerified)
            {
                throw AppException.Forbidden("Please verify your email before posting a task");
            }

            if (dto.SkillIds.Count > 10)
            {
                throw AppException.BadRequest("You can select at most 10 skills");
            }
            if (dto.SkillIds.GroupBy(s => s).Any(g => g.Count() > 1))
            {
                throw AppException.BadRequest("Duplicate skill ids are not allowed");
            }

            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null)
            {
                throw AppException.NotFound("Category not found");
            }
            if (!category.IsActive)
            {
                throw AppException.BadRequest("This category is not active");
            }

            if (dto.Deadline <= DateTime.UtcNow.AddHours(1))
            {
                throw AppException.BadRequest("Deadline must be at least 1 hour from now");
            }

            if (dto.SkillIds.Count > 0)
            {
                var validSkillIds = await _db.Skills
                    .Where(s => dto.SkillIds.Contains(s.Id))
                    .Select(s => s.Id)
                    .ToListAsync();
                var invalid = dto.SkillIds.Except(validSkillIds).ToList();
                if (invalid.Count > 0)
                {
                    throw AppException.BadRequest("One or more skill ids do not exist");
                }
            }

            var now = DateTime.UtcNow;
            var task = new TaskItem
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                CategoryId = dto.CategoryId,
                PosterId = userId,
                Budget = dto.Budget,
                Deadline = dto.Deadline,
                Status = "Open",
                CreatedAt = now,
                UpdatedAt = now
            };

            foreach (var skillId in dto.SkillIds)
            {
                task.TaskSkills.Add(new TaskSkill { TaskId = task.Id, SkillId = skillId });
            }

            _db.TaskItems.Add(task);
            await _db.SaveChangesAsync();

            return await GetByIdAsync(userId, task.Id);
        }

        public async Task<PagedResult<TaskDto>> GetAsync(int userId, TaskSearchDto search)
        {
            if (search.Page < 1) search.Page = 1;
            if (search.PageSize < 1) search.PageSize = 10;
            if (search.PageSize > 50) search.PageSize = 50;

            if (search.MinBudget.HasValue && search.MaxBudget.HasValue
                && search.MinBudget > search.MaxBudget)
            {
                throw AppException.BadRequest("minBudget can not be greater than maxBudget");
            }

            var query = _db.TaskItems
                .Include(t => t.Category)
                .Include(t => t.TaskSkills).ThenInclude(ts => ts.Skill)
                .Include(t => t.Attachments)
                .Where(t => !t.IsDeleted && t.Status == "Open")
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search.Search))
            {
                string term = search.Search.Trim().ToLower();
                query = query.Where(t => t.Title.ToLower().Contains(term)
                    || t.Description.ToLower().Contains(term));
            }
            if (search.CategoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == search.CategoryId.Value);
            }
            if (search.MinBudget.HasValue)
            {
                query = query.Where(t => t.Budget >= search.MinBudget.Value);
            }
            if (search.MaxBudget.HasValue)
            {
                query = query.Where(t => t.Budget <= search.MaxBudget.Value);
            }
            if (search.DeadlineBefore.HasValue)
            {
                query = query.Where(t => t.Deadline <= search.DeadlineBefore.Value);
            }
            if (search.SkillId.HasValue)
            {
                query = query.Where(t => t.TaskSkills.Any(ts => ts.SkillId == search.SkillId.Value));
            }

            query = search.SortBy switch
            {
                "budget_asc" => query.OrderBy(t => t.Budget),
                "budget_desc" => query.OrderByDescending(t => t.Budget),
                "deadline" => query.OrderBy(t => t.Deadline),
                _ => query.OrderByDescending(t => t.CreatedAt)
            };

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((search.Page - 1) * search.PageSize)
                .Take(search.PageSize)
                .ToListAsync();

            return new PagedResult<TaskDto>
            {
                Items = items.Select(MapToDto).ToList(),
                Page = search.Page,
                PageSize = search.PageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / search.PageSize)
            };
        }

        public async Task<TaskDto> GetByIdAsync(int userId, int taskId)
        {
            var task = await _db.TaskItems
                .Include(t => t.Category)
                .Include(t => t.TaskSkills).ThenInclude(ts => ts.Skill)
                .Include(t => t.Attachments)
                .Include(t => t.Applications)
                .FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted);

            if (task == null)
            {
                throw AppException.NotFound("Task not found");
            }

            return MapToDto(task);
        }

        public async Task<TaskDto> UpdateAsync(int userId, int taskId, UpdateTaskDto dto)
        {
            var task = await _db.TaskItems
                .Include(t => t.TaskSkills)
                .FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted);

            if (task == null)
            {
                throw AppException.NotFound("Task not found");
            }
            if (task.PosterId != userId)
            {
                throw AppException.Forbidden("Only the poster can edit this task");
            }
            if (task.Status != "Open")
            {
                throw AppException.BadRequest("Only open tasks can be edited");
            }

            if (dto.SkillIds.Count > 10)
            {
                throw AppException.BadRequest("You can select at most 10 skills");
            }
            if (dto.SkillIds.GroupBy(s => s).Any(g => g.Count() > 1))
            {
                throw AppException.BadRequest("Duplicate skill ids are not allowed");
            }

            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null)
            {
                throw AppException.NotFound("Category not found");
            }
            if (!category.IsActive)
            {
                throw AppException.BadRequest("This category is not active");
            }

            if (dto.SkillIds.Count > 0)
            {
                var validSkillIds = await _db.Skills
                    .Where(s => dto.SkillIds.Contains(s.Id))
                    .Select(s => s.Id)
                    .ToListAsync();
                var invalid = dto.SkillIds.Except(validSkillIds).ToList();
                if (invalid.Count > 0)
                {
                    throw AppException.BadRequest("One or more skill ids do not exist");
                }
            }

            task.Title = dto.Title.Trim();
            task.Description = dto.Description.Trim();
            task.CategoryId = dto.CategoryId;
            task.Budget = dto.Budget;
            task.Deadline = dto.Deadline;
            task.UpdatedAt = DateTime.UtcNow;

            await _taskSkillRepo.RemoveByTaskAsync(task.Id);
            foreach (var skillId in dto.SkillIds)
            {
                task.TaskSkills.Add(new TaskSkill { TaskId = task.Id, SkillId = skillId });
            }

            await _db.SaveChangesAsync();
            return await GetByIdAsync(userId, task.Id);
        }

        public async Task DeleteAsync(int userId, int taskId)
        {
            var task = await _db.TaskItems
                .Include(t => t.Applications)
                .FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted);

            if (task == null)
            {
                throw AppException.NotFound("Task not found");
            }
            if (task.PosterId != userId)
            {
                throw AppException.Forbidden("Only the poster can delete this task");
            }
            if (task.Status != "Open")
            {
                throw AppException.BadRequest("Only open tasks can be deleted");
            }

            var now = DateTime.UtcNow;
            task.IsDeleted = true;
            task.UpdatedAt = now;

            foreach (var app in task.Applications.Where(a => a.Status == "Pending"))
            {
                app.Status = "Rejected";
                app.RejectReason = "Task was deleted by the poster";
                app.DecidedAt = now;
                app.UpdatedAt = now;
            }

            await _db.SaveChangesAsync();
        }

        public async Task<TaskDto> CancelAsync(int userId, int taskId, CancelTaskDto dto)
        {
            var task = await _db.TaskItems
                .Include(t => t.Applications)
                .Include(t => t.Assignments)
                .FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted);

            if (task == null)
            {
                throw AppException.NotFound("Task not found");
            }
            if (task.PosterId != userId)
            {
                throw AppException.Forbidden("Only the poster can cancel this task");
            }

            var now = DateTime.UtcNow;
            bool canCancel;
            if (task.Status == "Open")
            {
                canCancel = true;
            }
            else if (task.Status == "InProgress" && task.Deadline <= now)
            {
                canCancel = true;
            }
            else
            {
                canCancel = false;
            }
            if (!canCancel)
            {
                throw AppException.BadRequest("This task can not be cancelled at the moment");
            }

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                task.Status = "Cancelled";
                task.CancelReason = dto.Reason.Trim();
                task.UpdatedAt = now;

                var activeAssignment = task.Assignments.FirstOrDefault(a => a.Status == "Active");
                if (activeAssignment != null)
                {
                    activeAssignment.Status = "Cancelled";
                    activeAssignment.EndedAt = now;
                    activeAssignment.EndNote = dto.Reason.Trim();
                    activeAssignment.UpdatedAt = now;

                    var app = await _applicationRepo.GetByIdAsync(activeAssignment.ApplicationId);
                    if (app != null && app.Status == "Pending")
                    {
                        app.Status = "Rejected";
                        app.RejectReason = dto.Reason.Trim();
                        app.DecidedAt = now;
                        app.UpdatedAt = now;
                    }
                }

                foreach (var app in task.Applications.Where(a => a.Status == "Pending"))
                {
                    app.Status = "Rejected";
                    app.RejectReason = "Task was cancelled";
                    app.DecidedAt = now;
                    app.UpdatedAt = now;
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                throw AppException.Conflict("This task was changed by someone else. Please refresh and try again");
            }

            return await GetByIdAsync(userId, task.Id);
        }

        public async Task<TaskDto> RepostAsync(int userId, int taskId, RepostTaskDto dto)
        {
            var task = await _db.TaskItems
                .Include(t => t.TaskSkills)
                .FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted);

            if (task == null)
            {
                throw AppException.NotFound("Task not found");
            }
            if (task.PosterId != userId)
            {
                throw AppException.Forbidden("Only the poster can repost this task");
            }
            if (task.Status != "Expired" && task.Status != "Cancelled")
            {
                throw AppException.BadRequest("Only expired or cancelled tasks can be reposted");
            }

            var category = await _categoryRepo.GetByIdAsync(task.CategoryId);
            if (category == null || !category.IsActive)
            {
                throw AppException.BadRequest("This category is not active");
            }

            if (dto.Deadline <= DateTime.UtcNow)
            {
                throw AppException.BadRequest("Deadline must be a future date");
            }

            var now = DateTime.UtcNow;
            var newTask = new TaskItem
            {
                Title = task.Title,
                Description = task.Description,
                CategoryId = task.CategoryId,
                PosterId = userId,
                Budget = dto.Budget ?? task.Budget,
                Deadline = dto.Deadline,
                Status = "Open",
                RepostedFromTaskId = task.Id,
                CreatedAt = now,
                UpdatedAt = now
            };

            foreach (var ts in task.TaskSkills)
            {
                newTask.TaskSkills.Add(new TaskSkill { SkillId = ts.SkillId });
            }

            _db.TaskItems.Add(newTask);
            await _db.SaveChangesAsync();

            return await GetByIdAsync(userId, newTask.Id);
        }

        public async Task<AttachmentDto> AddAttachmentAsync(int userId, int taskId, string fileName, Stream stream,
            string contentType, long size)
        {
            var task = await _db.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted);

            if (task == null)
            {
                throw AppException.NotFound("Task not found");
            }
            if (task.PosterId != userId)
            {
                throw AppException.Forbidden("Only the poster can add attachments");
            }
            if (task.Status != "Open" && task.Status != "InProgress")
            {
                throw AppException.BadRequest("Attachments can only be added to open or in progress tasks");
            }

            var count = await _db.TaskAttachments.CountAsync(a => a.TaskId == taskId);
            if (count >= 5)
            {
                throw AppException.BadRequest("A task can have at most 5 attachments");
            }

            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            var allowed = new[] { ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".txt", ".jpg", ".jpeg", ".png", ".zip" };
            if (string.IsNullOrEmpty(ext) || !allowed.Contains(ext))
            {
                throw AppException.BadRequest("This file type is not allowed");
            }

            if (size <= 0 || size > 10485760)
            {
                throw AppException.BadRequest("File size must be between 1 byte and 10 MB");
            }

            var storedName = Guid.NewGuid().ToString() + ext;
            var storedPath = _fileStorage.Save($"tasks/{taskId}", storedName, stream);

            var attachment = new TaskAttachment
            {
                TaskId = taskId,
                FileName = fileName.Trim(),
                StoredPath = storedPath,
                ContentType = contentType,
                SizeBytes = size,
                CreatedAt = DateTime.UtcNow
            };

            await _attachmentRepo.AddAsync(attachment);

            return new AttachmentDto
            {
                Id = attachment.Id,
                FileName = attachment.FileName,
                SizeBytes = attachment.SizeBytes
            };
        }

        public async Task DeleteAttachmentAsync(int userId, int taskId, int attachmentId)
        {
            var attachment = await _attachmentRepo.GetByIdAndTaskAsync(attachmentId, taskId);
            if (attachment == null)
            {
                throw AppException.NotFound("Attachment not found");
            }

            var task = await _db.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted);
            if (task == null)
            {
                throw AppException.NotFound("Task not found");
            }
            if (task.PosterId != userId)
            {
                throw AppException.Forbidden("Only the poster can delete attachments");
            }

            _fileStorage.Delete(attachment.StoredPath);
            await _attachmentRepo.DeleteAsync(attachment);
        }

        public async Task<AttachmentStreamDto> GetAttachmentAsync(int taskId, int attachmentId)
        {
            var attachment = await _attachmentRepo.GetByIdAndTaskAsync(attachmentId, taskId);
            if (attachment == null)
            {
                throw AppException.NotFound("Attachment not found");
            }

            return new AttachmentStreamDto
            {
                Stream = _fileStorage.OpenRead(attachment.StoredPath),
                ContentType = attachment.ContentType,
                FileName = attachment.FileName
            };
        }

        public async Task<List<TaskDto>> GetMyPostedAsync(int userId)
        {
            var tasks = await _db.TaskItems
                .Include(t => t.TaskSkills).ThenInclude(ts => ts.Skill)
                .Where(t => t.PosterId == userId && !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return tasks.Select(MapToDto).ToList();
        }

        public async Task<List<TaskDto>> GetMyWorkAsync(int userId)
        {
            var taskIds = await _db.TaskAssignments
                .Where(a => a.WorkerId == userId && (a.Status == "Active" || a.Status == "Completed"))
                .Select(a => a.TaskId)
                .ToListAsync();

            var tasks = await _db.TaskItems
                .Include(t => t.TaskSkills).ThenInclude(ts => ts.Skill)
                .Where(t => taskIds.Contains(t.Id) && !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return tasks.Select(MapToDto).ToList();
        }

        private TaskDto MapToDto(TaskItem t)
        {
            return new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                CategoryId = t.CategoryId,
                CategoryName = t.Category?.Name ?? string.Empty,
                PosterId = t.PosterId,
                PosterName = t.Poster?.FullName ?? string.Empty,
                Budget = t.Budget,
                Deadline = t.Deadline,
                Status = t.Status,
                CompletedAt = t.CompletedAt,
                CancelReason = t.CancelReason,
                IsDeleted = t.IsDeleted,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                Skills = t.TaskSkills.Select(ts => new SkillDto { Id = ts.Skill.Id, Name = ts.Skill.Name }).ToList(),
                Attachments = t.Attachments.Select(a => new AttachmentDto { Id = a.Id, FileName = a.FileName, SizeBytes = a.SizeBytes }).ToList(),
                ApplicationCount = t.Applications.Count
            };
        }
    }
}
