using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Projects.Domain.Entities;

namespace TaskFlow.Persistence.Configurations.Projects;

/// <summary>
/// EF Core configuration for Project entity
/// Table naming convention: Projects_{Entity}
/// </summary>
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects_Project");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasMaxLength(2000);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasIndex(p => p.OwnerId);
        builder.HasIndex(p => p.Status);

        // Configure Milestones as owned collection
        builder.OwnsMany(p => p.Milestones, milestoneBuilder =>
        {
            milestoneBuilder.ToTable("Projects_Milestone");
            milestoneBuilder.Property(m => m.Id);
            milestoneBuilder.Property(m => m.Name).HasMaxLength(200);
            milestoneBuilder.Property(m => m.TargetDate);
            milestoneBuilder.Property(m => m.Progress);
        });

        // Configure Members as owned collection
        builder.OwnsMany(p => p.Members, memberBuilder =>
        {
            memberBuilder.ToTable("Projects_ProjectMember");
            memberBuilder.Property(m => m.UserId);
            memberBuilder.Property(m => m.Role).HasConversion<string>().HasMaxLength(50);
            memberBuilder.Property(m => m.JoinedAt);
        });

        // Ignore domain events
        builder.Ignore(p => p.DomainEvents);
    }
}
