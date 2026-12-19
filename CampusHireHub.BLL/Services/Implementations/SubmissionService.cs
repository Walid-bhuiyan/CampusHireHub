using System.ComponentModel.DataAnnotations;
using AutoMapper;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.BLL.Services.Implementations;

public class SubmissionService : ISubmissionService
{
    private readonly ISubmissionRepository _submissions;
    private readonly ITaskAssignmentRepository _assignments;
    private readonly ITaskItemRepository _tasks;
    private readonly IMapper _mapper;

    public SubmissionService(ISubmissionRepository submissions, ITaskAssignmentRepository assignments,
        ITaskItemRepository tasks, IMapper mapper)
    {
        _submissions = submissions;
        _assignments = assignments;
        _tasks = tasks;
        _mapper = mapper;
    }

    public async Task<SubmissionDto> CreateAsync(int assignmentId, string note,
        List<SubmissionFile> files, List<string> links)
    {
        var assignment = await _assignments.GetByIdAsync(assignmentId)
            ?? throw AppException.NotFound("Assignment not found");
        if (assignment.Status != "Active" || assignment.Task.IsDeleted || assignment.Task.Status != "InProgress")
            throw AppException.Conflict("Assignment is not in progress");
        var history = (await _submissions.GetByTaskAsync(assignment.TaskId))
            .Where(s => s.AssignmentId == assignmentId).ToList();
        if (history.Any(s => s.Status == "Pending" || s.Status == "Approved"))
            throw AppException.Conflict("A pending or approved submission already exists");
        int version = history.Count == 0 ? 1 : history.Max(s => s.VersionNo) + 1;
        if (version > 4)
            throw AppException.Conflict("Revision limit reached");
        if (string.IsNullOrWhiteSpace(note) || note.Trim().Length > 2000)
            throw AppException.BadRequest("Note must contain 1 to 2000 characters");
        if (files.Count > 5)
            throw AppException.BadRequest("At most five files are allowed");
        foreach (var file in files)
            Validate(file);
        var urlValidator = new UrlAttribute();
        if (links.Any(l => string.IsNullOrWhiteSpace(l) || l.Length > 500 || !urlValidator.IsValid(l)))
            throw AppException.BadRequest("A submission link is invalid");

        var now = DateTime.UtcNow;
        var submission = new Submission
        {
            AssignmentId = assignmentId,
            VersionNo = version,
            Note = note.Trim(),
            CreatedAt = now,
            UpdatedAt = now,
            Files = files,
            Links = links.Select(l => new SubmissionLink { Url = l.Trim() }).ToList()
        };
        assignment.Task.Status = "Submitted";
        assignment.Task.UpdatedAt = now;
        await _submissions.AddAsync(submission);
        await SaveAsync();
        return _mapper.Map<SubmissionDto>(submission);
    }

    public async Task<List<SubmissionDto>> GetHistoryAsync(int taskId)
    {
        if (await _tasks.GetByIdAsync(taskId) == null)
            throw AppException.NotFound("Task not found");
        return _mapper.Map<List<SubmissionDto>>(await _submissions.GetByTaskAsync(taskId));
    }

    public async Task<SubmissionDto> RequestRevisionAsync(int id, string reason)
    {
        var submission = await _submissions.GetByIdAsync(id)
            ?? throw AppException.NotFound("Submission not found");
        CheckPending(submission);
        if (submission.VersionNo >= 4)
            throw AppException.Conflict("Maximum of three revisions reached");
        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 1000)
            throw AppException.BadRequest("Revision reason must contain 1 to 1000 characters");
        var now = DateTime.UtcNow;
        submission.Status = "RevisionRequested";
        submission.RevisionReason = reason.Trim();
        submission.ReviewedAt = now;
        submission.UpdatedAt = now;
        submission.Assignment.Task.Status = "InProgress";
        submission.Assignment.Task.UpdatedAt = now;
        await SaveAsync();
        return _mapper.Map<SubmissionDto>(submission);
    }

    public async Task<SubmissionDto> ApproveAsync(int id, bool automatic = false)
    {
        var submission = await _submissions.GetByIdAsync(id)
            ?? throw AppException.NotFound("Submission not found");
        CheckPending(submission);
        if (automatic && submission.CreatedAt > DateTime.UtcNow.AddDays(-7))
            throw AppException.Conflict("Submission is not due for automatic approval");
        Complete(submission, automatic);
        await SaveAsync();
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

    private static void CheckPending(Submission submission)
    {
        if (submission.Status != "Pending" || submission.Assignment.Status != "Active" ||
            submission.Assignment.Task.Status != "Submitted" || submission.Assignment.Task.IsDeleted)
            throw AppException.Conflict("Submission is not pending for an active task");
    }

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

    private static void Validate(object value)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(value, new ValidationContext(value), results, true))
            throw AppException.BadRequest(string.Join(" ", results.Select(r => r.ErrorMessage)));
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