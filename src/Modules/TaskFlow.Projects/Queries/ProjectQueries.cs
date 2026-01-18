using TaskFlow.Shared.CQRS;
using TaskFlow.Projects.DTOs;
using TaskFlow.Projects.Domain.Entities;
using TaskFlow.Projects.Domain.Repositories;

namespace TaskFlow.Projects.Queries;

/// <summary>
/// Query to get a project by ID
/// </summary>
public record GetProjectByIdQuery(Guid ProjectId) : IQuery<ProjectDto?>;

/// <summary>
/// Handler for GetProjectByIdQuery
/// </summary>
public class GetProjectByIdQueryHandler : IQueryHandler<GetProjectByIdQuery, ProjectDto?>
{
    private readonly IProjectRepository _projectRepository;

    public GetProjectByIdQueryHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectDto?> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
        {
            return null;
        }

        return MapToDto(project);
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
/// Query to get all projects
/// </summary>
public record GetAllProjectsQuery(ProjectStatus? Status = null) : IQuery<IReadOnlyList<ProjectDto>>;

/// <summary>
/// Handler for GetAllProjectsQuery
/// </summary>
public class GetAllProjectsQueryHandler : IQueryHandler<GetAllProjectsQuery, IReadOnlyList<ProjectDto>>
{
    private readonly IProjectRepository _projectRepository;

    public GetAllProjectsQueryHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<IReadOnlyList<ProjectDto>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
    {
        var projects = await _projectRepository.GetAllAsync(cancellationToken);
        
        if (request.Status.HasValue)
        {
            projects = projects.Where(p => p.Status == request.Status.Value).ToList();
        }

        return projects.Select(MapToDto).ToList();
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
/// Query to get projects by owner
/// </summary>
public record GetProjectsByOwnerQuery(Guid OwnerId) : IQuery<IReadOnlyList<ProjectDto>>;

/// <summary>
/// Handler for GetProjectsByOwnerQuery
/// </summary>
public class GetProjectsByOwnerQueryHandler : IQueryHandler<GetProjectsByOwnerQuery, IReadOnlyList<ProjectDto>>
{
    private readonly IProjectRepository _projectRepository;

    public GetProjectsByOwnerQueryHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<IReadOnlyList<ProjectDto>> Handle(GetProjectsByOwnerQuery request, CancellationToken cancellationToken)
    {
        var projects = await _projectRepository.GetByOwnerIdAsync(request.OwnerId, cancellationToken);
        
        return projects.Select(MapToDto).ToList();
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
