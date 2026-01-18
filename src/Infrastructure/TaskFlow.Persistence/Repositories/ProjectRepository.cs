using Microsoft.EntityFrameworkCore;
using TaskFlow.Projects.Domain.Entities;
using TaskFlow.Projects.Domain.Repositories;

namespace TaskFlow.Persistence.Repositories;

/// <summary>
/// Project repository implementation using EF Core
/// </summary>
public class ProjectRepository : RepositoryBase<Project>, IProjectRepository
{
    public ProjectRepository(TaskFlowDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<Project>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.OwnerId == ownerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Project>> GetByStatusAsync(ProjectStatus status, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.Status == status)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Project>> GetProjectsByMemberIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.Members.Any(m => m.UserId == userId))
            .ToListAsync(cancellationToken);
    }
}
