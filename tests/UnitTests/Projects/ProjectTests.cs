using FluentAssertions;
using TaskFlow.Projects.Domain.Entities;

namespace TaskFlow.UnitTests.Projects;

/// <summary>
/// Unit tests for Project aggregate root
/// </summary>
public class ProjectTests
{
    [Fact]
    public void Create_ShouldReturnProject_WithCorrectProperties()
    {
        // Arrange
        var name = "TaskFlow MVP";
        var ownerId = Guid.NewGuid();
        var startDate = DateTime.UtcNow;

        // Act
        var project = Project.Create(name, ownerId, startDate);

        // Assert
        project.Name.Should().Be(name);
        project.OwnerId.Should().Be(ownerId);
        project.StartDate.Should().Be(startDate);
        project.Status.Should().Be(ProjectStatus.Planning);
    }

    [Fact]
    public void Create_ShouldRaise_ProjectCreatedEvent()
    {
        // Arrange & Act
        var project = Project.Create("Test Project", Guid.NewGuid(), DateTime.UtcNow);

        // Assert
        project.DomainEvents.Should().ContainSingle();
        project.DomainEvents.First().Should().BeOfType<ProjectCreatedEvent>();
    }

    [Fact]
    public void AddMilestone_ShouldAdd_MilestoneToProject()
    {
        // Arrange
        var project = Project.Create("Test Project", Guid.NewGuid(), DateTime.UtcNow);
        var milestoneName = "Phase 1 Complete";
        var targetDate = DateTime.UtcNow.AddDays(30);

        // Act
        project.AddMilestone(milestoneName, targetDate);

        // Assert
        project.Milestones.Should().ContainSingle();
        project.Milestones.First().Name.Should().Be(milestoneName);
        project.Milestones.First().TargetDate.Should().Be(targetDate);
        project.Milestones.First().Progress.Should().Be(0);
    }

    [Fact]
    public void UpdateMilestoneProgress_ShouldUpdate_Progress()
    {
        // Arrange
        var project = Project.Create("Test Project", Guid.NewGuid(), DateTime.UtcNow);
        project.AddMilestone("Phase 1", DateTime.UtcNow.AddDays(30));
        var milestoneId = project.Milestones.First().Id;

        // Act
        project.UpdateMilestoneProgress(milestoneId, 50);

        // Assert
        project.Milestones.First().Progress.Should().Be(50);
    }

    [Fact]
    public void UpdateMilestoneProgress_ShouldClamp_ProgressBetween0And100()
    {
        // Arrange
        var project = Project.Create("Test Project", Guid.NewGuid(), DateTime.UtcNow);
        project.AddMilestone("Phase 1", DateTime.UtcNow.AddDays(30));
        var milestoneId = project.Milestones.First().Id;

        // Act
        project.UpdateMilestoneProgress(milestoneId, 150);

        // Assert
        project.Milestones.First().Progress.Should().Be(100);
    }

    [Fact]
    public void UpdateMilestoneProgress_ShouldRaiseEvent_WhenComplete()
    {
        // Arrange
        var project = Project.Create("Test Project", Guid.NewGuid(), DateTime.UtcNow);
        project.AddMilestone("Phase 1", DateTime.UtcNow.AddDays(30));
        project.ClearDomainEvents();
        var milestoneId = project.Milestones.First().Id;

        // Act
        project.UpdateMilestoneProgress(milestoneId, 100);

        // Assert
        project.DomainEvents.Should().ContainSingle();
        project.DomainEvents.First().Should().BeOfType<MilestoneReachedEvent>();
    }

    [Fact]
    public void AddMember_ShouldAdd_MemberToProject()
    {
        // Arrange
        var project = Project.Create("Test Project", Guid.NewGuid(), DateTime.UtcNow);
        var userId = Guid.NewGuid();

        // Act
        project.AddMember(userId, ProjectRole.Developer);

        // Assert
        project.Members.Should().ContainSingle();
        project.Members.First().UserId.Should().Be(userId);
        project.Members.First().Role.Should().Be(ProjectRole.Developer);
    }

    [Fact]
    public void AddMember_ShouldNotAdd_DuplicateMember()
    {
        // Arrange
        var project = Project.Create("Test Project", Guid.NewGuid(), DateTime.UtcNow);
        var userId = Guid.NewGuid();
        project.AddMember(userId, ProjectRole.Developer);

        // Act
        project.AddMember(userId, ProjectRole.Tester);

        // Assert
        project.Members.Should().ContainSingle();
    }

    [Fact]
    public void RemoveMember_ShouldRemove_MemberFromProject()
    {
        // Arrange
        var project = Project.Create("Test Project", Guid.NewGuid(), DateTime.UtcNow);
        var userId = Guid.NewGuid();
        project.AddMember(userId, ProjectRole.Developer);

        // Act
        project.RemoveMember(userId);

        // Assert
        project.Members.Should().BeEmpty();
    }

    [Fact]
    public void StartProject_ShouldChange_StatusToActive()
    {
        // Arrange
        var project = Project.Create("Test Project", Guid.NewGuid(), DateTime.UtcNow);

        // Act
        project.StartProject();

        // Assert
        project.Status.Should().Be(ProjectStatus.Active);
    }

    [Fact]
    public void CompleteProject_ShouldChange_StatusToCompletedAndSetEndDate()
    {
        // Arrange
        var project = Project.Create("Test Project", Guid.NewGuid(), DateTime.UtcNow);
        project.ClearDomainEvents();

        // Act
        project.CompleteProject();

        // Assert
        project.Status.Should().Be(ProjectStatus.Completed);
        project.EndDate.Should().NotBeNull();
        project.DomainEvents.Should().ContainSingle();
        project.DomainEvents.First().Should().BeOfType<ProjectCompletedEvent>();
    }
}
