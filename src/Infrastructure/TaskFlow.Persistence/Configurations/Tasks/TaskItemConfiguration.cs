using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Tasks.Domain.Entities;

namespace TaskFlow.Persistence.Configurations.Tasks;

/// <summary>
/// EF Core configuration for TaskItem entity
/// Table naming convention: Tasks_{Entity}
/// </summary>
public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("Tasks_Task");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(t => t.Description)
            .HasMaxLength(5000);

        builder.Property(t => t.Priority)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasIndex(t => t.ProjectId);
        builder.HasIndex(t => t.AssigneeId);
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.DueDate);

        // Configure Comments as owned collection
        builder.OwnsMany(t => t.Comments, commentBuilder =>
        {
            commentBuilder.ToTable("Tasks_TaskComment");
            commentBuilder.Property(c => c.Id);
            commentBuilder.Property(c => c.AuthorId);
            commentBuilder.Property(c => c.Content).HasMaxLength(2000);
            commentBuilder.Property(c => c.CreatedAt);
        });

        // Store Tags as JSON
        builder.Property(t => t.Tags)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList().AsReadOnly());

        // Store Dependencies as JSON or separate table
        builder.Property(t => t.Dependencies)
            .HasConversion(
                v => string.Join(',', v.Select(g => g.ToString())),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => Guid.Parse(s)).ToList().AsReadOnly());

        // Ignore domain events
        builder.Ignore(t => t.DomainEvents);
    }
}
