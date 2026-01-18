using Microsoft.EntityFrameworkCore;
using TaskFlow.Shared.Domain;
using TaskFlow.Users.Domain.Entities;
using TaskFlow.Projects.Domain.Entities;
using TaskFlow.Tasks.Domain.Entities;
using TaskFlow.Messaging;

namespace TaskFlow.Persistence;

/// <summary>
/// Main DbContext for the TaskFlow application with single database strategy
/// Table naming convention: {Module}_{Entity}
/// </summary>
public class TaskFlowDbContext : DbContext
{
    private readonly IEventBus? _eventBus;

    public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options) : base(options)
    {
    }

    public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options, IEventBus eventBus) : base(options)
    {
        _eventBus = eventBus;
    }

    // Users Module
    public DbSet<User> Users => Set<User>();
    public DbSet<Team> Teams => Set<Team>();

    // Projects Module
    public DbSet<Project> Projects => Set<Project>();

    // Tasks Module
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskFlowDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Update timestamps for modified entities
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Property(nameof(BaseEntity.UpdatedAt)).CurrentValue = DateTime.UtcNow;
            }
        }

        // Collect domain events before saving
        var aggregateRoots = ChangeTracker
            .Entries<AggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = aggregateRoots
            .SelectMany(a => a.DomainEvents)
            .ToList();

        // Clear events before saving to avoid duplicate dispatch
        aggregateRoots.ForEach(a => a.ClearDomainEvents());

        var result = await base.SaveChangesAsync(cancellationToken);

        // Dispatch domain events after successful save
        if (_eventBus is not null)
        {
            foreach (var domainEvent in domainEvents)
            {
                await _eventBus.PublishAsync((dynamic)domainEvent, cancellationToken);
            }
        }

        return result;
    }
}

