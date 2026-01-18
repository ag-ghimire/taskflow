using FluentAssertions;
using TaskFlow.Tasks.Domain.Entities;
using Entities = TaskFlow.Tasks.Domain.Entities;

namespace TaskFlow.UnitTests.Tasks;

/// <summary>
/// Unit tests for TaskItem aggregate root
/// </summary>
public class TaskItemTests
{
    [Fact]
    public void Create_ShouldReturnTask_WithCorrectProperties()
    {
        // Arrange
        var title = "Implement login feature";
        var projectId = Guid.NewGuid();
        var priority = Priority.High;

        // Act
        var task = TaskItem.Create(title, projectId, priority);

        // Assert
        task.Title.Should().Be(title);
        task.ProjectId.Should().Be(projectId);
        task.Priority.Should().Be(priority);
        task.Status.Should().Be(Entities.TaskStatus.Todo);
        task.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_ShouldRaise_TaskCreatedEvent()
    {
        // Arrange & Act
        var task = TaskItem.Create("Test Task", Guid.NewGuid());

        // Assert
        task.DomainEvents.Should().ContainSingle();
        task.DomainEvents.First().Should().BeOfType<TaskCreatedEvent>();
    }

    [Fact]
    public void AssignTo_ShouldRaise_TaskAssignedEvent()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", Guid.NewGuid());
        task.ClearDomainEvents(); // Clear creation event
        var assigneeId = Guid.NewGuid();

        // Act
        task.AssignTo(assigneeId);

        // Assert
        task.AssigneeId.Should().Be(assigneeId);
        task.DomainEvents.Should().ContainSingle();
        task.DomainEvents.First().Should().BeOfType<TaskAssignedEvent>();
    }

    [Fact]
    public void ChangeStatus_ShouldUpdate_StatusAndRaiseEvent()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", Guid.NewGuid());
        task.ClearDomainEvents();

        // Act
        task.ChangeStatus(Entities.TaskStatus.InProgress);

        // Assert
        task.Status.Should().Be(Entities.TaskStatus.InProgress);
        task.DomainEvents.Should().ContainSingle();
        var @event = task.DomainEvents.First() as TaskStatusChangedEvent;
        @event!.PreviousStatus.Should().Be(Entities.TaskStatus.Todo);
        @event.NewStatus.Should().Be(Entities.TaskStatus.InProgress);
    }

    [Fact]
    public void AddComment_ShouldAdd_CommentToTask()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", Guid.NewGuid());
        var authorId = Guid.NewGuid();
        var content = "This needs review";

        // Act
        task.AddComment(authorId, content);

        // Assert
        task.Comments.Should().ContainSingle();
        task.Comments.First().Content.Should().Be(content);
        task.Comments.First().AuthorId.Should().Be(authorId);
    }

    [Fact]
    public void AddTag_ShouldAdd_TagToTask()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", Guid.NewGuid());

        // Act
        task.AddTag("urgent");
        task.AddTag("frontend");

        // Assert
        task.Tags.Should().HaveCount(2);
        task.Tags.Should().Contain("urgent");
        task.Tags.Should().Contain("frontend");
    }

    [Fact]
    public void AddTag_ShouldNotAdd_DuplicateTag()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", Guid.NewGuid());
        task.AddTag("urgent");

        // Act
        task.AddTag("URGENT"); // Same tag, different case

        // Assert
        task.Tags.Should().ContainSingle();
    }

    [Fact]
    public void AddDependency_ShouldAdd_DependencyToTask()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", Guid.NewGuid());
        var dependsOnId = Guid.NewGuid();

        // Act
        task.AddDependency(dependsOnId);

        // Assert
        task.Dependencies.Should().ContainSingle();
        task.Dependencies.Should().Contain(dependsOnId);
        task.IsBlocked.Should().BeTrue();
    }

    [Fact]
    public void AddDependency_ShouldNotAllowSelfDependency()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", Guid.NewGuid());

        // Act
        task.AddDependency(task.Id);

        // Assert
        task.Dependencies.Should().BeEmpty();
    }

    [Fact]
    public void LogHours_ShouldAccumulate_ActualHours()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", Guid.NewGuid());

        // Act
        task.LogHours(2);
        task.LogHours(3);

        // Assert
        task.ActualHours.Should().Be(5);
    }

    [Fact]
    public void IsOverdue_ShouldReturnTrue_WhenPastDueDateAndNotDone()
    {
        // Arrange
        var task = TaskItem.Create(
            "Test Task", 
            Guid.NewGuid(),
            dueDate: DateTime.UtcNow.AddDays(-1)); // Yesterday

        // Assert
        task.IsOverdue.Should().BeTrue();
    }

    [Fact]
    public void IsOverdue_ShouldReturnFalse_WhenDone()
    {
        // Arrange
        var task = TaskItem.Create(
            "Test Task", 
            Guid.NewGuid(),
            dueDate: DateTime.UtcNow.AddDays(-1));
        task.ChangeStatus(Entities.TaskStatus.Done);

        // Assert
        task.IsOverdue.Should().BeFalse();
    }
}
