using TaskFlow.Shared.CQRS;
using TaskFlow.Users.DTOs;
using TaskFlow.Users.Domain.Repositories;

namespace TaskFlow.Users.Queries;

/// <summary>
/// Query to get a user by ID
/// </summary>
public record GetUserByIdQuery(Guid UserId) : IQuery<UserDto?>;

/// <summary>
/// Handler for GetUserByIdQuery
/// </summary>
public class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserDto?>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return null;
        }

        return new UserDto(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Role.ToString(),
            user.IsActive,
            user.Skills.Select(s => new SkillDto(s.Name, s.ProficiencyLevel)).ToList(),
            user.CreatedAt,
            user.UpdatedAt);
    }
}

/// <summary>
/// Query to get all users with optional filtering
/// </summary>
public record GetAllUsersQuery(bool? ActiveOnly = null) : IQuery<IReadOnlyList<UserDto>>;

/// <summary>
/// Handler for GetAllUsersQuery
/// </summary>
public class GetAllUsersQueryHandler : IQueryHandler<GetAllUsersQuery, IReadOnlyList<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetAllUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IReadOnlyList<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        
        if (request.ActiveOnly == true)
        {
            users = users.Where(u => u.IsActive).ToList();
        }

        return users.Select(user => new UserDto(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Role.ToString(),
            user.IsActive,
            user.Skills.Select(s => new SkillDto(s.Name, s.ProficiencyLevel)).ToList(),
            user.CreatedAt,
            user.UpdatedAt)).ToList();
    }
}
