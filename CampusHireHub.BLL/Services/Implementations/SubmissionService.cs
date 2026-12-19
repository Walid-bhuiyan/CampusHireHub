using AutoMapper;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.DTOs.Task;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.BLL.Services.Implementations;

public class SubmissionService : ISubmissionService
{
    private const long MaxFileSize = 20 * 1024 * 1024;
    private static readonly string[] AllowedExtensions =
        { ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".txt", ".jpg", ".jpeg", ".png", ".zip", ".rar" };

    private readonly ISubmissionRepository _submissions;
    private readonly ITaskAssignmentRepository _assignments;
    private readonly ITaskItemRepository _tasks;
    private readonly IFileStorageService _fileStorage;
    private readonly INotificationService _notifications;
    private readonly IMapper _mapper;

    public SubmissionService(ISubmissionRepository submissions, ITaskAssignmentRepository assignments,
        ITaskItemRepository tasks, IFileStorageService fileStorage, INotificationService notifications, IMapper mapper)
    {
        _submissions = submissions;
        _assignments = assignments;
        _tasks = tasks;
        _fileStorage = fileStorage;
        _notifications = notifications;
        _mapper = mapper;
    }

    public async Task<SubmissionDto> CreateAsync(int userId, int taskId, string note,
        List<UploadFileDto> files, List<string> links)
    {
        if (await _tasks.GetByIdAsync(taskId) == null)
            throw AppException.NotFound("Task not found");

        // only the worker of the active assignment can submit
        var assignment = (await _assignments.GetByTaskAsync(taskId))
            .FirstOrDefault(a => a.Status == "Active" && a.WorkerId == userId)
            ?? throw AppException.Forbidden("Only the active worker of this task can submit work");
        assignment = (await _assignments.GetByIdAsync(assignment.Id))!;

        if (assignment.Task.IsDeleted || assignment.Task.Status != "InProgress")
            throw AppException.Conflict("Work can only be submitted while the task is in progress");

        var history = (await _submissions.GetByTaskAsync(taskId))
            .Where(s => s.AssignmentId == assignment.Id).ToList();
        if (history.Any(s => s.Status == "Pending" || s.Status == "Approved"))
            throw AppException.Conflict("A pending or approved submission already exists");
        int version = history.Count == 0 ? 1 : history.Max(s => s.VersionNo) + 1;
        if (version > 4)
            throw AppException.Conflict("Revision limit reached");

        if (string.IsNullOrWhiteSpace(note) || note.Trim().Length > 2000)
            throw AppException.BadRequest("Note must contain 1 to 2000 characters");
        if (files.Count == 0 && links.Count == 0)
            throw AppException.BadRequest("Add at least one file or link");
        if (files.Count > 5)
            throw AppException.BadRequest("At most five files are allowed");
        if (links.Count > 5)
            throw AppException.BadRequest("At most five links are allowed");

        foreach (var file in files)
        {
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                throw AppException.BadRequest($"File type {ext} is not allowed");
            if (file.Size <= 0 || file.Size > MaxFileSize)
                throw AppException.BadRequest("Each file must be between 1 byte and 20 MB");
        }
        foreach (var link in links)
        {
            if (!Uri.TryCreate(link?.Trim(), UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) || link!.Length > 500)
                throw AppException.BadRequest("Links must be valid http/https urls (max 500 characters)");
        }

        var now = DateTime.UtcNow;
        var submission = new Submission
        {
            AssignmentId = assignment.Id,
            VersionNo = version,
            Note = note.Trim(),
            Status = "Pending",
            CreatedAt = now,
            UpdatedAt = now,
            Links = links.Select(l => new SubmissionLink { Url = l.Trim() }).ToList()
        };

        foreach (var file in files)
        {
            string storedName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            string storedPath = _fileStorage.Save($"submissions/{assignment.Id}", storedName, file.Content);
            submission.Files.Add(new SubmissionFile
            {
                FileName = Path.GetFileName(file.FileName),
                StoredPath = storedPath,
                ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                SizeBytes = file.Size,
                CreatedAt = now
            });
        }

        assignment.Task.Status = "Submitted";
        assignment.Task.UpdatedAt = now;
        await _submissions.AddAsync(submission);
        await SaveAsync();
        await NotifyAsync(assignment.Task.PosterId, "Work submitted",
            $"New work was submitted for \"{assignment.Task.Title}\"", submission.Id);
        return _mapper.Map<SubmissionDto>(submission);
    }

    public async Task<List<SubmissionDto>> GetHistoryAsync(int userId, bool isAdmin, int taskId)
    {
        var task = await _tasks.GetByIdAsync(taskId) ?? throw AppException.NotFound("Task not found");
        if (!isAdmin && task.PosterId != userId)
        {
            var assignments = await _assignments.GetByTaskAsync(taskId);
            if (!assignments.Any(a => a.WorkerId == userId))
                throw AppException.Forbidden("You are not allowed to see submissions of this task");
        }
        return _mapper.Map<List<SubmissionDto>>(await _submissions.GetByTaskAsync(taskId));
    }

    public async Task<AttachmentStreamDto> GetFileAsync(int userId, bool isAdmin, int submissionId, int fileId)
    {
        var submission = await _submissions.GetByIdAsync(submissionId)
            ?? throw AppException.NotFound("Submission not found");
        if (!isAdmin && submission.Assignment.WorkerId != userId && submission.Assignment.Task.PosterId != userId)
            throw AppException.Forbidden("You are not allowed to download this file");

        var file = submission.Files.FirstOrDefault(f => f.Id == fileId)
            ?? throw AppException.NotFound("File not found");

        return new AttachmentStreamDto
        {
            Stream = _fileStorage.OpenRead(file.StoredPath),
            ContentType = file.ContentType,
            FileName = file.FileName
        };
    }

    public async Task<SubmissionDto> RequestRevisionAsync(int userId, int id, string reason)
    {
        var submission = await GetForPosterAsync(userId, id);
        if (submission.VersionNo >= 4)
            throw AppException.Conflict("Maximum of three revisions reached, please approve or cancel");

        var now = DateTime.UtcNow;
        submission.Status = "RevisionRequested";
        submission.RevisionReason = reason.Trim();
        submission.ReviewedAt = now;
        submission.UpdatedAt = now;
        submission.Assignment.Task.Status = "InProgress";
        submission.Assignment.Task.UpdatedAt = now;
        await SaveAsync();
        await NotifyAsync(submission.Assignment.WorkerId, "Revision requested",
            $"The poster asked for changes on \"{submission.Assignment.Task.Title}\"", submission.Id);
        return _mapper.Map<SubmissionDto>(submission);
    }

    public async Task<SubmissionDto> ApproveAsync(int userId, int id)
    {
        var submission = await GetForPosterAsync(userId, id);
        Complete(submission, false);
        await SaveAsync();
        await NotifyAsync(submission.Assignment.WorkerId, "Work approved",
            $"Your work on \"{submission.Assignment.Task.Title}\" was approved", submission.Id);
        return _mapper.Map<SubmissionDto>(submission);
    }

    public async Task AutoApproveDueAsync()
    {
        var due = await _submissions.GetPendingBeforeAsync(DateTime.UtcNow.AddDays(-7));
        foreach (var submission in due)
        {
            if (submission.Assignment.Status == "Active" &&
                submission.Assignment.Task.Status == "Submitted" && !submission.Assignment.Task.IsDeleted)
                Complete(submission, true);
        }
        if (due.Count > 0)
            await SaveAsync();
    }

    // a notification should never break the main action
    private async Task NotifyAsync(int userId, string title, string message, int submissionId)
    {
        try
        {
            await _notifications.CreateAsync(userId, "Submission", title, message, "Submission", submissionId);
        }
        catch (Exception)
        {
        }
    }

    private async Task<Submission> GetForPosterAsync(int userId, int id)
    {
        var submission = await _submissions.GetByIdAsync(id)
            ?? throw AppException.NotFound("Submission not found");
        if (submission.Assignment.Task.PosterId != userId)
            throw AppException.Forbidden("Only the task poster can review this submission");
        if (submission.Status != "Pending" || submission.Assignment.Status != "Active" ||
            submission.Assignment.Task.Status != "Submitted" || submission.Assignment.Task.IsDeleted)
            throw AppException.Conflict("Submission is not pending for an active task");
        return submission;
    }

    // approve = submission Approved + assignment Completed + task Completed, all in one SaveChanges
    private static void Complete(Submission submission, bool automatic)
    {
        var now = DateTime.UtcNow;
        submission.Status = "Approved";
        submission.IsAutoApproved = automatic;
        submission.ReviewedAt = now;
        submission.UpdatedAt = now;
        submission.Assignment.Status = "Completed";
        submission.Assignment.EndedAt = now;
        submission.Assignment.UpdatedAt = now;
        submission.Assignment.Task.Status = "Completed";
        submission.Assignment.Task.CompletedAt = now;
        submission.Assignment.Task.UpdatedAt = now;
    }

    private async Task SaveAsync()
    {
        try
        {
            await _submissions.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw AppException.Conflict("Task changed. Refresh and try again");
        }
    }
}
