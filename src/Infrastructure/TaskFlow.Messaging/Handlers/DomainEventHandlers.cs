using MediatR;
using Microsoft.Extensions.Logging;
using TaskFlow.Users.Domain.Entities;
using TaskFlow.Projects.Domain.Entities;
using TaskFlow.Tasks.Domain.Entities;

namespace TaskFlow.Messaging.Handlers;

/// <summary>
/// Handler for UserCreatedEvent - logs when a user is created
/// </summary>
public class UserCreatedEventHandler : INotificationHandler<UserCreatedEvent>
{
    private readonly ILogger<UserCreatedEventHandler> _logger;

    public UserCreatedEventHandler(ILogger<UserCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(UserCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("User created: {UserId} with email {Email}", 
            notification.UserId, notification.Email);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Handler for ProjectCreatedEvent - logs when a project is created
/// </summary>
public class ProjectCreatedEventHandler : INotificationHandler<ProjectCreatedEvent>
{
    private readonly ILogger<ProjectCreatedEventHandler> _logger;

    public ProjectCreatedEventHandler(ILogger<ProjectCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProjectCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Project created: {ProjectId} '{Name}' by owner {OwnerId}", 
            notification.ProjectId, notification.Name, notification.OwnerId);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Handler for TaskCreatedEvent - logs when a task is created
/// </summary>
public class TaskCreatedEventHandler : INotificationHandler<TaskCreatedEvent>
{
    private readonly ILogger<TaskCreatedEventHandler> _logger;

    public TaskCreatedEventHandler(ILogger<TaskCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(TaskCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Task created: {TaskId} '{Title}' in project {ProjectId}", 
            notification.TaskId, notification.Title, notification.ProjectId);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Handler for TaskAssignedEvent - logs task assignments
/// </summary>
public class TaskAssignedEventHandler : INotificationHandler<TaskAssignedEvent>
{
    private readonly ILogger<TaskAssignedEventHandler> _logger;

    public TaskAssignedEventHandler(ILogger<TaskAssignedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(TaskAssignedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Task {TaskId} assigned to {AssigneeId} (previously: {PreviousAssigneeId})", 
            notification.TaskId, notification.AssigneeId, notification.PreviousAssigneeId);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Handler for ProjectCompletedEvent - logs project completion
/// </summary>
public class ProjectCompletedEventHandler : INotificationHandler<ProjectCompletedEvent>
{
    private readonly ILogger<ProjectCompletedEventHandler> _logger;

    public ProjectCompletedEventHandler(ILogger<ProjectCompletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProjectCompletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Project completed: {ProjectId} '{Name}'", 
            notification.ProjectId, notification.Name);
        return Task.CompletedTask;
    }
}
