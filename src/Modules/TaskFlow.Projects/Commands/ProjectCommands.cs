using TaskFlow.Shared.CQRS;
using TaskFlow.Shared.Common;
using TaskFlow.Projects.DTOs;
using TaskFlow.Projects.Domain.Entities;
using TaskFlow.Projects.Domain.Repositories;

namespace TaskFlow.Projects.Commands;

/// <summary>
/// Command to create a new project
/// </summary>
public record CreateProjectCommand(
    string Name,
    Guid OwnerId,
    DateTime StartDate,
    string? Description = null) : ICommand<Result<ProjectDto>>;

/// <summary>
/// Handler for CreateProjectCommand
/// </summary>
public class CreateProjectCommandHandler : ICommandHandler<CreateProjectCommand, Result<ProjectDto>>
{
    private readonly IProjectRepository _projectRepository;

    public CreateProjectCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<Result<ProjectDto>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = Project.Create(request.Name, request.OwnerId, request.StartDate, request.Description);
        
        await _projectRepository.AddAsync(project, cancellationToken);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        var dto = MapToDto(project);
        return Result<ProjectDto>.Success(dto);
    }

    private static ProjectDto MapToDto(Project project)
    {
        return new ProjectDto(
            project.Id,
            project.Name,
            project.Description,
            project.StartDate,
            project.EndDate,
            project.Status.ToString(),
            project.OwnerId,
            project.Milestones.Select(m => new MilestoneDto(m.Id, m.Name, m.TargetDate, m.Progress)).ToList(),
            project.Members.Select(m => new ProjectMemberDto(m.UserId, m.Role.ToString(), m.JoinedAt)).ToList(),
            project.CreatedAt,
            project.UpdatedAt);
    }
}

/// <summary>
/// Command to add a member to a project
/// </summary>
public record AddProjectMemberCommand(
    Guid ProjectId,
    Guid UserId,
    ProjectRole Role) : ICommand<Result>;

/// <summary>
/// Handler for AddProjectMemberCommand
/// </summary>
public class AddProjectMemberCommandHandler : ICommandHandler<AddProjectMemberCommand, Result>
{
    private readonly IProjectRepository _projectRepository;

    public AddProjectMemberCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<Result> Handle(AddProjectMemberCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
        {
            return Result.Failure("Project not found.");
        }

        project.AddMember(request.UserId, request.Role);
        
        await _projectRepository.UpdateAsync(project, cancellationToken);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

/// <summary>
/// Command to add a milestone to a project
/// </summary>
public record AddMilestoneCommand(
    Guid ProjectId,
    string Name,
    DateTime TargetDate) : ICommand<Result>;

/// <summary>
/// Handler for AddMilestoneCommand
/// </summary>
public class AddMilestoneCommandHandler : ICommandHandler<AddMilestoneCommand, Result>
{
    private readonly IProjectRepository _projectRepository;

    public AddMilestoneCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<Result> Handle(AddMilestoneCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
        {
            return Result.Failure("Project not found.");
        }

        project.AddMilestone(request.Name, request.TargetDate);
        
        await _projectRepository.UpdateAsync(project, cancellationToken);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

/// <summary>
/// Command to start a project
/// </summary>
public record StartProjectCommand(Guid ProjectId) : ICommand<Result>;

/// <summary>
/// Handler for StartProjectCommand
/// </summary>
public class StartProjectCommandHandler : ICommandHandler<StartProjectCommand, Result>
{
    private readonly IProjectRepository _projectRepository;

    public StartProjectCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<Result> Handle(StartProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
        {
            return Result.Failure("Project not found.");
        }

        project.StartProject();
        
        await _projectRepository.UpdateAsync(project, cancellationToken);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
