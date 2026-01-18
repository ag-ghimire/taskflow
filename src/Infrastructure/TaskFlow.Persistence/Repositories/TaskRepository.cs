using Microsoft.EntityFrameworkCore;
using TaskFlow.Tasks.Domain.Entities;
using TaskFlow.Tasks.Domain.Repositories;

namespace TaskFlow.Persistence.Repositories;

/// <summary>
/// Task repository implementation using EF Core
/// </summary>
public class TaskRepository : RepositoryBase<TaskItem>, ITaskRepository
{
    public TaskRepository(TaskFlowDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<TaskItem>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.ProjectId == projectId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskItem>> GetByAssigneeIdAsync(Guid assigneeId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.AssigneeId == assigneeId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskItem>> GetByStatusAsync(TaskFlow.Tasks.Domain.Entities.TaskStatus status, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.Status == status)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskItem>> GetOverdueTasksAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.DueDate.HasValue && 
                        t.DueDate.Value < DateTime.UtcNow && 
                        t.Status != TaskFlow.Tasks.Domain.Entities.TaskStatus.Done)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskItem>> GetSubtasksAsync(Guid parentTaskId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.ParentTaskId == parentTaskId)
            .ToListAsync(cancellationToken);
    }
}
