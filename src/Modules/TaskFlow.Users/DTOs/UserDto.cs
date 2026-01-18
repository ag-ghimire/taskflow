namespace TaskFlow.Users.DTOs;

/// <summary>
/// Data transfer object for User responses
/// </summary>
public record UserDto(
    Guid Id,
    string Email,
    string DisplayName,
    string Role,
    bool IsActive,
    IReadOnlyList<SkillDto> Skills,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// Data transfer object for skills
/// </summary>
public record SkillDto(string Name, int ProficiencyLevel);
