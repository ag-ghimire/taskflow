using TaskFlow.Shared.CQRS;
using TaskFlow.Shared.Common;
using TaskFlow.Users.DTOs;
using TaskFlow.Users.Domain.Entities;
using TaskFlow.Users.Domain.Repositories;

namespace TaskFlow.Users.Commands;

/// <summary>
/// Command to update a user's profile
/// </summary>
public record UpdateUserCommand(
    Guid UserId,
    string DisplayName) : ICommand<Result<UserDto>>;

/// <summary>
/// Handler for UpdateUserCommand
/// </summary>
public class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result<UserDto>.Failure("User not found.");
        }

        user.UpdateProfile(request.DisplayName);
        
        await _userRepository.UpdateAsync(user, cancellationToken);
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

/// <summary>
/// Command to deactivate a user
/// </summary>
public record DeactivateUserCommand(Guid UserId) : ICommand<Result>;

/// <summary>
/// Handler for DeactivateUserCommand
/// </summary>
public class DeactivateUserCommandHandler : ICommandHandler<DeactivateUserCommand, Result>
{
    private readonly IUserRepository _userRepository;

    public DeactivateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure("User not found.");
        }

        user.Deactivate();
        
        await _userRepository.UpdateAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

/// <summary>
/// Command to add a skill to a user
/// </summary>
public record AddUserSkillCommand(
    Guid UserId,
    string SkillName,
    int ProficiencyLevel) : ICommand<Result>;

/// <summary>
/// Handler for AddUserSkillCommand
/// </summary>
public class AddUserSkillCommandHandler : ICommandHandler<AddUserSkillCommand, Result>
{
    private readonly IUserRepository _userRepository;

    public AddUserSkillCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result> Handle(AddUserSkillCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure("User not found.");
        }

        user.AddSkill(request.SkillName, request.ProficiencyLevel);
        
        await _userRepository.UpdateAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
