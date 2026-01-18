namespace TaskFlow.Shared.Domain;

/// <summary>
/// Base class for all entities in the domain
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; protected set; }
    
    protected void MarkAsModified()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
