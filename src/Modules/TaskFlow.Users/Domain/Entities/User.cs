using TaskFlow.Shared.Domain;

namespace TaskFlow.Users.Domain.Entities;

/// <summary>
/// User aggregate root - represents a system user
/// </summary>
public class User : AggregateRoot
{
    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; } = true;
    
    // Navigation properties
    private readonly List<Skill> _skills = new();
    public IReadOnlyCollection<Skill> Skills => _skills.AsReadOnly();
    
    private readonly List<Guid> _teamIds = new();
    public IReadOnlyCollection<Guid> TeamIds => _teamIds.AsReadOnly();

    private User() { } // EF Core constructor

    public static User Create(string email, string displayName, UserRole role = UserRole.Developer)
    {
        var user = new User
        {
            Email = email,
            DisplayName = displayName,
            Role = role
        };
        
        user.RaiseDomainEvent(new UserCreatedEvent(user.Id, email));
        return user;
    }

    public void UpdateProfile(string displayName)
    {
        DisplayName = displayName;
        MarkAsModified();
    }

    public void ChangeRole(UserRole newRole)
    {
        Role = newRole;
        MarkAsModified();
    }

    public void AddSkill(string skillName, int proficiencyLevel)
    {
        if (!_skills.Any(s => s.Name.Equals(skillName, StringComparison.OrdinalIgnoreCase)))
        {
            _skills.Add(new Skill(skillName, proficiencyLevel));
            MarkAsModified();
        }
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsModified();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsModified();
    }
}

/// <summary>
/// User role enumeration
/// </summary>
public enum UserRole
{
    Admin = 0,
    Manager = 1,
    Developer = 2,
    Viewer = 3
}

/// <summary>
/// Skill value object
/// </summary>
public record Skill(string Name, int ProficiencyLevel);

/// <summary>
/// Domain event raised when a user is created
/// </summary>
public record UserCreatedEvent(Guid UserId, string Email) : DomainEvent;
