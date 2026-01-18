using TaskFlow.Shared.Domain;

namespace TaskFlow.Users.Domain.Entities;

/// <summary>
/// Team aggregate root - represents a group of users working together
/// </summary>
public class Team : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid ManagerId { get; private set; }

    private readonly List<TeamMember> _members = new();
    public IReadOnlyCollection<TeamMember> Members => _members.AsReadOnly();

    private Team() { } // EF Core constructor

    public static Team Create(string name, Guid managerId, string? description = null)
    {
        var team = new Team
        {
            Name = name,
            ManagerId = managerId,
            Description = description
        };

        team.RaiseDomainEvent(new TeamCreatedEvent(team.Id, name));
        return team;
    }

    public void AddMember(Guid userId, TeamRole role = TeamRole.Member)
    {
        if (_members.Any(m => m.UserId == userId))
            return;

        _members.Add(new TeamMember(userId, role, DateTime.UtcNow));
        RaiseDomainEvent(new UserAddedToTeamEvent(Id, userId));
        MarkAsModified();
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

    public void UpdateName(string name)
    {
        Name = name;
        MarkAsModified();
    }

    public void ChangeManager(Guid newManagerId)
    {
        ManagerId = newManagerId;
        MarkAsModified();
    }
}

/// <summary>
/// Team member value object
/// </summary>
public record TeamMember(Guid UserId, TeamRole Role, DateTime JoinedAt);

/// <summary>
/// Team role enumeration
/// </summary>
public enum TeamRole
{
    Lead = 0,
    Member = 1,
    Observer = 2
}

/// <summary>
/// Domain event raised when a team is created
/// </summary>
public record TeamCreatedEvent(Guid TeamId, string TeamName) : DomainEvent;

/// <summary>
/// Domain event raised when a user is added to a team
/// </summary>
public record UserAddedToTeamEvent(Guid TeamId, Guid UserId) : DomainEvent;
