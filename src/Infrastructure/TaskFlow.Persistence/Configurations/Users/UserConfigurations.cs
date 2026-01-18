using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Users.Domain.Entities;

namespace TaskFlow.Persistence.Configurations.Users;

/// <summary>
/// EF Core configuration for User entity
/// Table naming convention: Users_{Entity}
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users_User");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Email)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(u => u.DisplayName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(u => u.Role)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasIndex(u => u.Email)
            .IsUnique();

        // Configure Skills as owned collection
        builder.OwnsMany(u => u.Skills, skillBuilder =>
        {
            skillBuilder.ToTable("Users_UserSkill");
            skillBuilder.Property(s => s.Name).HasMaxLength(100);
            skillBuilder.Property(s => s.ProficiencyLevel);
        });

        // TeamIds stored as JSON or separate table
        builder.Ignore(u => u.TeamIds); // For now, handled via Team membership

        // Ignore domain events - not persisted
        builder.Ignore(u => u.DomainEvents);
    }
}

/// <summary>
/// EF Core configuration for Team entity
/// </summary>
public class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("Users_Team");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(t => t.Description)
            .HasMaxLength(500);

        // Configure Members as owned collection
        builder.OwnsMany(t => t.Members, memberBuilder =>
        {
            memberBuilder.ToTable("Users_TeamMember");
            memberBuilder.Property(m => m.UserId);
            memberBuilder.Property(m => m.Role).HasConversion<string>().HasMaxLength(50);
            memberBuilder.Property(m => m.JoinedAt);
        });

        // Ignore domain events
        builder.Ignore(t => t.DomainEvents);
    }
}
