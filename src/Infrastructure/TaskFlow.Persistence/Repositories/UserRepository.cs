using Microsoft.EntityFrameworkCore;
using TaskFlow.Users.Domain.Entities;
using TaskFlow.Users.Domain.Repositories;

namespace TaskFlow.Persistence.Repositories;

/// <summary>
/// User repository implementation using EF Core
/// </summary>
public class UserRepository : RepositoryBase<User>, IUserRepository
{
    public UserRepository(TaskFlowDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<IReadOnlyList<User>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(u => u.Role == role)
            .ToListAsync(cancellationToken);
    }
}

/// <summary>
/// Team repository implementation using EF Core
/// </summary>
public class TeamRepository : RepositoryBase<Team>, ITeamRepository
{
    public TeamRepository(TaskFlowDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<Team>> GetByManagerIdAsync(Guid managerId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.ManagerId == managerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Team>> GetTeamsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.Members.Any(m => m.UserId == userId))
            .ToListAsync(cancellationToken);
    }
}
