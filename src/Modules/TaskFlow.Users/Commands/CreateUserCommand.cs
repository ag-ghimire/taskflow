using TaskFlow.Shared.CQRS;
using TaskFlow.Shared.Common;
using TaskFlow.Users.DTOs;
using TaskFlow.Users.Domain.Entities;
using TaskFlow.Users.Domain.Repositories;

namespace TaskFlow.Users.Commands;

/// <summary>
/// Command to create a new user
/// </summary>
public record CreateUserCommand(
    string Email,
    string DisplayName,
    UserRole Role = UserRole.Developer) : ICommand<Result<UserDto>>;

/// <summary>
/// Handler for CreateUserCommand
/// </summary>
public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public CreateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Check if user with email already exists
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser is not null)
        {
            return Result<UserDto>.Failure("A user with this email already exists.");
        }

        // Create new user
        var user = User.Create(request.Email, request.DisplayName, request.Role);
        
        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        var dto = new UserDto(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Role.ToString(),
            user.IsActive,
            user.Skills.Select(s => new SkillDto(s.Name, s.ProficiencyLevel)).ToList(),
            user.CreatedAt,
            user.UpdatedAt);

        return Result<UserDto>.Success(dto);
    }
}
