using TaskFlow.Shared.Domain;

namespace TaskFlow.Tasks.Domain.Entities;

/// <summary>
/// Task aggregate root - represents a unit of work to be completed
/// </summary>
public class TaskItem : AggregateRoot
{
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Priority Priority { get; private set; } = Priority.Medium;
    public TaskStatus Status { get; private set; } = TaskStatus.Todo;
    public DateTime? DueDate { get; private set; }
    public int EstimatedHours { get; private set; }
    public int ActualHours { get; private set; }
    
    public Guid ProjectId { get; private set; }
    public Guid? AssigneeId { get; private set; }
    public Guid? ParentTaskId { get; private set; }

    private readonly List<TaskComment> _comments = new();
    public IReadOnlyCollection<TaskComment> Comments => _comments.AsReadOnly();

    private readonly List<string> _tags = new();
    public IReadOnlyCollection<string> Tags => _tags.AsReadOnly();

    private readonly List<Guid> _dependencies = new();
    public IReadOnlyCollection<Guid> Dependencies => _dependencies.AsReadOnly();

    private TaskItem() { } // EF Core constructor

    public static TaskItem Create(
        string title, 
        Guid projectId, 
        Priority priority = Priority.Medium,
        string? description = null,
        DateTime? dueDate = null,
        int estimatedHours = 0,
        Guid? parentTaskId = null)
    {
        var task = new TaskItem
        {
            Title = title,
            ProjectId = projectId,
            Priority = priority,
            Description = description,
            DueDate = dueDate,
            EstimatedHours = estimatedHours,
            ParentTaskId = parentTaskId,
            Status = TaskStatus.Todo
        };

        task.RaiseDomainEvent(new TaskCreatedEvent(task.Id, title, projectId));
        return task;
    }

    public void UpdateDetails(string title, string? description, Priority priority, DateTime? dueDate, int estimatedHours)
    {
        Title = title;
        Description = description;
        Priority = priority;
        DueDate = dueDate;
        EstimatedHours = estimatedHours;
        MarkAsModified();
    }

    public void AssignTo(Guid? assigneeId)
    {
        var previousAssignee = AssigneeId;
        AssigneeId = assigneeId;
        
        if (assigneeId.HasValue)
        {
            RaiseDomainEvent(new TaskAssignedEvent(Id, assigneeId.Value, previousAssignee));
        }
        MarkAsModified();
    }

    public void ChangeStatus(TaskStatus newStatus)
    {
        var previousStatus = Status;
        Status = newStatus;
        
        RaiseDomainEvent(new TaskStatusChangedEvent(Id, previousStatus, newStatus));
        MarkAsModified();
    }

    public void AddComment(Guid authorId, string content)
    {
        var comment = new TaskComment(Guid.NewGuid(), authorId, content, DateTime.UtcNow);
        _comments.Add(comment);
        MarkAsModified();
    }

    public void AddTag(string tag)
    {
        if (!_tags.Contains(tag, StringComparer.OrdinalIgnoreCase))
        {
            _tags.Add(tag);
            MarkAsModified();
        }
    }

    public void RemoveTag(string tag)
    {
        _tags.RemoveAll(t => t.Equals(tag, StringComparison.OrdinalIgnoreCase));
        MarkAsModified();
    }

    public void AddDependency(Guid dependsOnTaskId)
    {
        if (!_dependencies.Contains(dependsOnTaskId) && dependsOnTaskId != Id)
        {
            _dependencies.Add(dependsOnTaskId);
            MarkAsModified();
        }
    }

    public void RemoveDependency(Guid dependsOnTaskId)
    {
        _dependencies.Remove(dependsOnTaskId);
        MarkAsModified();
    }

    public void LogHours(int hours)
    {
        ActualHours += hours;
        MarkAsModified();
    }

    public bool IsOverdue => DueDate.HasValue && DueDate.Value < DateTime.UtcNow && Status != TaskStatus.Done;
    public bool IsBlocked => Dependencies.Any();
}

/// <summary>
/// Task priority enumeration
/// </summary>
public enum Priority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

/// <summary>
/// Task status enumeration
/// </summary>
public enum TaskStatus
{
    Todo = 0,
    InProgress = 1,
    InReview = 2,
    Done = 3,
    Blocked = 4,
    Cancelled = 5
}

/// <summary>
/// Task comment value object
/// </summary>
public record TaskComment(Guid Id, Guid AuthorId, string Content, DateTime CreatedAt);

/// <summary>
/// Domain event raised when a task is created
/// </summary>
public record TaskCreatedEvent(Guid TaskId, string Title, Guid ProjectId) : DomainEvent;

/// <summary>
/// Domain event raised when a task is assigned
/// </summary>
public record TaskAssignedEvent(Guid TaskId, Guid AssigneeId, Guid? PreviousAssigneeId) : DomainEvent;

/// <summary>
/// Domain event raised when a task status changes
/// </summary>
public record TaskStatusChangedEvent(Guid TaskId, TaskStatus PreviousStatus, TaskStatus NewStatus) : DomainEvent;
