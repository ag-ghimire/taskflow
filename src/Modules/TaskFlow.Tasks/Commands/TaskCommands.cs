using TaskFlow.Shared.CQRS;
using TaskFlow.Shared.Common;
using TaskFlow.Tasks.DTOs;
using TaskFlow.Tasks.Domain.Entities;
using TaskFlow.Tasks.Domain.Repositories;

namespace TaskFlow.Tasks.Commands;

/// <summary>
/// Command to create a new task
/// </summary>
public record CreateTaskCommand(
    string Title,
    Guid ProjectId,
    Priority Priority = Priority.Medium,
    string? Description = null,
    DateTime? DueDate = null,
    int EstimatedHours = 0,
    Guid? ParentTaskId = null) : ICommand<Result<TaskDto>>;

/// <summary>
/// Handler for CreateTaskCommand
/// </summary>
public class CreateTaskCommandHandler : ICommandHandler<CreateTaskCommand, Result<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;

    public CreateTaskCommandHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<Result<TaskDto>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = TaskItem.Create(
            request.Title,
            request.ProjectId,
            request.Priority,
            request.Description,
            request.DueDate,
            request.EstimatedHours,
            request.ParentTaskId);
        
        await _taskRepository.AddAsync(task, cancellationToken);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        return Result<TaskDto>.Success(MapToDto(task));
    }

    private static TaskDto MapToDto(TaskItem task)
    {
        return new TaskDto(
            task.Id,
            task.Title,
            task.Description,
            task.Priority.ToString(),
            task.Status.ToString(),
            task.DueDate,
            task.EstimatedHours,
            task.ActualHours,
            task.ProjectId,
            task.AssigneeId,
            task.ParentTaskId,
            task.Comments.Select(c => new TaskCommentDto(c.Id, c.AuthorId, c.Content, c.CreatedAt)).ToList(),
            task.Tags.ToList(),
            task.Dependencies.ToList(),
            task.IsOverdue,
            task.IsBlocked,
            task.CreatedAt,
            task.UpdatedAt);
    }
}

/// <summary>
/// Command to assign a task to a user
/// </summary>
public record AssignTaskCommand(
    Guid TaskId,
    Guid? AssigneeId) : ICommand<Result>;

/// <summary>
/// Handler for AssignTaskCommand
/// </summary>
public class AssignTaskCommandHandler : ICommandHandler<AssignTaskCommand, Result>
{
    private readonly ITaskRepository _taskRepository;

    public AssignTaskCommandHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<Result> Handle(AssignTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task is null)
        {
            return Result.Failure("Task not found.");
        }

        task.AssignTo(request.AssigneeId);
        
        await _taskRepository.UpdateAsync(task, cancellationToken);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

/// <summary>
/// Command to change task status
/// </summary>
public record ChangeTaskStatusCommand(
    Guid TaskId,
    Domain.Entities.TaskStatus NewStatus) : ICommand<Result>;

/// <summary>
/// Handler for ChangeTaskStatusCommand
/// </summary>
public class ChangeTaskStatusCommandHandler : ICommandHandler<ChangeTaskStatusCommand, Result>
{
    private readonly ITaskRepository _taskRepository;

    public ChangeTaskStatusCommandHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<Result> Handle(ChangeTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task is null)
        {
            return Result.Failure("Task not found.");
        }

        task.ChangeStatus(request.NewStatus);
        
        await _taskRepository.UpdateAsync(task, cancellationToken);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

/// <summary>
/// Command to add a comment to a task
/// </summary>
public record AddTaskCommentCommand(
    Guid TaskId,
    Guid AuthorId,
    string Content) : ICommand<Result>;

/// <summary>
/// Handler for AddTaskCommentCommand
/// </summary>
public class AddTaskCommentCommandHandler : ICommandHandler<AddTaskCommentCommand, Result>
{
    private readonly ITaskRepository _taskRepository;

    public AddTaskCommentCommandHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<Result> Handle(AddTaskCommentCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task is null)
        {
            return Result.Failure("Task not found.");
        }

        task.AddComment(request.AuthorId, request.Content);
        
        await _taskRepository.UpdateAsync(task, cancellationToken);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

/// <summary>
/// Command to log hours on a task
/// </summary>
public record LogTaskHoursCommand(
    Guid TaskId,
    int Hours) : ICommand<Result>;

/// <summary>
/// Handler for LogTaskHoursCommand
/// </summary>
public class LogTaskHoursCommandHandler : ICommandHandler<LogTaskHoursCommand, Result>
{
    private readonly ITaskRepository _taskRepository;

    public LogTaskHoursCommandHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<Result> Handle(LogTaskHoursCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task is null)
        {
            return Result.Failure("Task not found.");
        }

        task.LogHours(request.Hours);
        
        await _taskRepository.UpdateAsync(task, cancellationToken);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
