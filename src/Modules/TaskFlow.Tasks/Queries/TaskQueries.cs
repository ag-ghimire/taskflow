using TaskFlow.Shared.CQRS;
using TaskFlow.Tasks.DTOs;
using TaskFlow.Tasks.Domain.Entities;
using TaskFlow.Tasks.Domain.Repositories;

namespace TaskFlow.Tasks.Queries;

/// <summary>
/// Query to get a task by ID
/// </summary>
public record GetTaskByIdQuery(Guid TaskId) : IQuery<TaskDto?>;

/// <summary>
/// Handler for GetTaskByIdQuery
/// </summary>
public class GetTaskByIdQueryHandler : IQueryHandler<GetTaskByIdQuery, TaskDto?>
{
    private readonly ITaskRepository _taskRepository;

    public GetTaskByIdQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<TaskDto?> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task is null)
        {
            return null;
        }

        return MapToDto(task);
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
/// Query to get all tasks with filtering
/// </summary>
public record GetAllTasksQuery(
    Guid? ProjectId = null,
    Guid? AssigneeId = null,
    Domain.Entities.TaskStatus? Status = null) : IQuery<IReadOnlyList<TaskDto>>;

/// <summary>
/// Handler for GetAllTasksQuery
/// </summary>
public class GetAllTasksQueryHandler : IQueryHandler<GetAllTasksQuery, IReadOnlyList<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;

    public GetAllTasksQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IReadOnlyList<TaskDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<TaskItem> tasks;

        if (request.ProjectId.HasValue)
        {
            tasks = await _taskRepository.GetByProjectIdAsync(request.ProjectId.Value, cancellationToken);
        }
        else if (request.AssigneeId.HasValue)
        {
            tasks = await _taskRepository.GetByAssigneeIdAsync(request.AssigneeId.Value, cancellationToken);
        }
        else if (request.Status.HasValue)
        {
            tasks = await _taskRepository.GetByStatusAsync(request.Status.Value, cancellationToken);
        }
        else
        {
            tasks = await _taskRepository.GetAllAsync(cancellationToken);
        }

        return tasks.Select(MapToDto).ToList();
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
/// Query to get overdue tasks
/// </summary>
public record GetOverdueTasksQuery() : IQuery<IReadOnlyList<TaskDto>>;

/// <summary>
/// Handler for GetOverdueTasksQuery
/// </summary>
public class GetOverdueTasksQueryHandler : IQueryHandler<GetOverdueTasksQuery, IReadOnlyList<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;

    public GetOverdueTasksQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IReadOnlyList<TaskDto>> Handle(GetOverdueTasksQuery request, CancellationToken cancellationToken)
    {
        var tasks = await _taskRepository.GetOverdueTasksAsync(cancellationToken);
        return tasks.Select(MapToDto).ToList();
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
