namespace TaskFlow.Projects.DTOs;

/// <summary>
/// Data transfer object for Project responses
/// </summary>
public record ProjectDto(
    Guid Id,
    string Name,
    string? Description,
    DateTime StartDate,
    DateTime? EndDate,
    string Status,
    Guid OwnerId,
    IReadOnlyList<MilestoneDto> Milestones,
    IReadOnlyList<ProjectMemberDto> Members,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// Data transfer object for Milestone
/// </summary>
public record MilestoneDto(
    Guid Id,
    string Name,
    DateTime TargetDate,
    int Progress);

/// <summary>
/// Data transfer object for ProjectMember
/// </summary>
public record ProjectMemberDto(
    Guid UserId,
    string Role,
    DateTime JoinedAt);
