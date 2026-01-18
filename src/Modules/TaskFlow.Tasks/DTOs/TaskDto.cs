namespace TaskFlow.Tasks.DTOs;

/// <summary>
/// Data transfer object for Task responses
/// </summary>
public record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    string Priority,
    string Status,
    DateTime? DueDate,
    int EstimatedHours,
    int ActualHours,
    Guid ProjectId,
    Guid? AssigneeId,
    Guid? ParentTaskId,
    IReadOnlyList<TaskCommentDto> Comments,
    IReadOnlyList<string> Tags,
    IReadOnlyList<Guid> Dependencies,
    bool IsOverdue,
    bool IsBlocked,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// Data transfer object for Task comments
/// </summary>
public record TaskCommentDto(
    Guid Id,
    Guid AuthorId,
    string Content,
    DateTime CreatedAt);
