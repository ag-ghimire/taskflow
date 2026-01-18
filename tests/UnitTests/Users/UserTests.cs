using FluentAssertions;
using TaskFlow.Users.Domain.Entities;

namespace TaskFlow.UnitTests.Users;

/// <summary>
/// Unit tests for User aggregate root
/// </summary>
public class UserTests
{
    [Fact]
    public void Create_ShouldReturnUser_WithCorrectProperties()
    {
        // Arrange
        var email = "test@taskflow.com";
        var displayName = "John Doe";
        var role = UserRole.Developer;

        // Act
        var user = User.Create(email, displayName, role);

        // Assert
        user.Email.Should().Be(email);
        user.DisplayName.Should().Be(displayName);
        user.Role.Should().Be(role);
        user.IsActive.Should().BeTrue();
        user.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_ShouldRaise_UserCreatedEvent()
    {
        // Arrange & Act
        var user = User.Create("test@taskflow.com", "John Doe");

        // Assert
        user.DomainEvents.Should().ContainSingle();
        user.DomainEvents.First().Should().BeOfType<UserCreatedEvent>();
    }

    [Fact]
    public void UpdateProfile_ShouldUpdate_DisplayName()
    {
        // Arrange
        var user = User.Create("test@taskflow.com", "John Doe");
        var newName = "Jane Doe";

        // Act
        user.UpdateProfile(newName);

        // Assert
        user.DisplayName.Should().Be(newName);
    }

    [Fact]
    public void ChangeRole_ShouldUpdate_Role()
    {
        // Arrange
        var user = User.Create("test@taskflow.com", "John Doe", UserRole.Developer);

        // Act
        user.ChangeRole(UserRole.Manager);

        // Assert
        user.Role.Should().Be(UserRole.Manager);
    }

    [Fact]
    public void AddSkill_ShouldAdd_NewSkill()
    {
        // Arrange
        var user = User.Create("test@taskflow.com", "John Doe");

        // Act
        user.AddSkill("C#", 5);

        // Assert
        user.Skills.Should().ContainSingle();
        user.Skills.First().Name.Should().Be("C#");
        user.Skills.First().ProficiencyLevel.Should().Be(5);
    }

    [Fact]
    public void AddSkill_ShouldNotAdd_DuplicateSkill()
    {
        // Arrange
        var user = User.Create("test@taskflow.com", "John Doe");
        user.AddSkill("C#", 5);

        // Act
        user.AddSkill("c#", 3); // Same skill, different case

        // Assert
        user.Skills.Should().ContainSingle();
    }

    [Fact]
    public void Deactivate_ShouldSet_IsActiveToFalse()
    {
        // Arrange
        var user = User.Create("test@taskflow.com", "John Doe");

        // Act
        user.Deactivate();

        // Assert
        user.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Activate_ShouldSet_IsActiveToTrue()
    {
        // Arrange
        var user = User.Create("test@taskflow.com", "John Doe");
        user.Deactivate();

        // Act
        user.Activate();

        // Assert
        user.IsActive.Should().BeTrue();
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemove_AllEvents()
    {
        // Arrange
        var user = User.Create("test@taskflow.com", "John Doe");

        // Act
        user.ClearDomainEvents();

        // Assert
        user.DomainEvents.Should().BeEmpty();
    }
}
