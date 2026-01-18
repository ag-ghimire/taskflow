using TaskFlow.Shared.Domain;

namespace TaskFlow.Projects.Domain.Entities;

/// <summary>
/// Project aggregate root - represents a project containing tasks and milestones
/// </summary>
public class Project : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public ProjectStatus Status { get; private set; } = ProjectStatus.Planning;
    public Guid OwnerId { get; private set; }

    private readonly List<Milestone> _milestones = new();
    public IReadOnlyCollection<Milestone> Milestones => _milestones.AsReadOnly();

    private readonly List<ProjectMember> _members = new();
    public IReadOnlyCollection<ProjectMember> Members => _members.AsReadOnly();

    private Project() { } // EF Core constructor

    public static Project Create(string name, Guid ownerId, DateTime startDate, string? description = null)
    {
        var project = new Project
        {
            Name = name,
            OwnerId = ownerId,
            StartDate = startDate,
            Description = description,
            Status = ProjectStatus.Planning
        };

        project.RaiseDomainEvent(new ProjectCreatedEvent(project.Id, name, ownerId));
        return project;
    }

    public void UpdateDetails(string name, string? description, DateTime? endDate)
    {
        Name = name;
        Description = description;
        EndDate = endDate;
        MarkAsModified();
    }

    public void AddMilestone(string name, DateTime targetDate)
    {
        var milestone = new Milestone(Guid.NewGuid(), name, targetDate, 0);
        _milestones.Add(milestone);
        MarkAsModified();
    }

    public void UpdateMilestoneProgress(Guid milestoneId, int progress)
    {
        var milestone = _milestones.FirstOrDefault(m => m.Id == milestoneId);
        if (milestone != null)
        {
            var index = _milestones.IndexOf(milestone);
            _milestones[index] = milestone with { Progress = Math.Clamp(progress, 0, 100) };
            
            if (progress >= 100)
            {
                RaiseDomainEvent(new MilestoneReachedEvent(Id, milestoneId, milestone.Name));
            }
            MarkAsModified();
        }
    }

    public void AddMember(Guid userId, ProjectRole role)
    {
        if (!_members.Any(m => m.UserId == userId))
        {
            _members.Add(new ProjectMember(userId, role, DateTime.UtcNow));
            MarkAsModified();
        }
    }

    public void RemoveMember(Guid userId)
    {
        var member = _members.FirstOrDefault(m => m.UserId == userId);
        if (member != null)
        {
            _members.Remove(member);
            MarkAsModified();
        }
    }

    public void StartProject()
    {
        if (Status == ProjectStatus.Planning)
        {
            Status = ProjectStatus.Active;
            MarkAsModified();
        }
    }

    public void CompleteProject()
    {
        Status = ProjectStatus.Completed;
        EndDate = DateTime.UtcNow;
        RaiseDomainEvent(new ProjectCompletedEvent(Id, Name));
        MarkAsModified();
    }

    public void ArchiveProject()
    {
        Status = ProjectStatus.Archived;
        MarkAsModified();
    }
}

/// <summary>
/// Project status enumeration
/// </summary>
public enum ProjectStatus
{
    Planning = 0,
    Active = 1,
    OnHold = 2,
    Completed = 3,
    Archived = 4
}

/// <summary>
/// Project role enumeration
/// </summary>
public enum ProjectRole
{
    ProjectManager = 0,
    Developer = 1,
    Designer = 2,
    Tester = 3,
    Viewer = 4
}

/// <summary>
/// Milestone value object
/// </summary>
public record Milestone(Guid Id, string Name, DateTime TargetDate, int Progress);

/// <summary>
/// Project member value object
/// </summary>
public record ProjectMember(Guid UserId, ProjectRole Role, DateTime JoinedAt);

/// <summary>
/// Domain event raised when a project is created
/// </summary>
public record ProjectCreatedEvent(Guid ProjectId, string Name, Guid OwnerId) : DomainEvent;

/// <summary>
/// Domain event raised when a project is completed
/// </summary>
public record ProjectCompletedEvent(Guid ProjectId, string Name) : DomainEvent;

/// <summary>
/// Domain event raised when a milestone is reached
/// </summary>
public record MilestoneReachedEvent(Guid ProjectId, Guid MilestoneId, string MilestoneName) : DomainEvent;
