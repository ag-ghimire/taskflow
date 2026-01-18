using ArchUnitNET.Domain;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Xunit;
using TaskFlow.Shared.Domain;
using TaskFlow.Shared.CQRS;

namespace TaskFlow.ArchitectureTests;

public class NamingConventionTests : IClassFixture<ArchitectureTestFixture>
{
    private static readonly Architecture Architecture = ArchitectureTestFixture.Architecture;

    [Fact]
    public void Interfaces_ShouldStartWithI()
    {
        var rule = Interfaces().Should().HaveNameStartingWith("I")
            .Because("Standard .NET convention for interfaces is to start with 'I'");
        rule.Check(Architecture);
    }

    [Fact]
    public void DomainEvents_ShouldEndWithEvent()
    {
        var rule = Classes().That().AreAssignableTo(typeof(IDomainEvent))
            .Should().HaveNameEndingWith("Event")
            .Because("Domain events should be clearly identified by их name");
        rule.Check(Architecture);
    }

    [Fact]
    public void Commands_ShouldEndWithCommand()
    {
        var rule = Classes().That().AreAssignableTo(typeof(ICommand)).Or().AreAssignableTo(typeof(ICommand<>))
            .Should().HaveNameEndingWith("Command")
            .Because("CQRS Commands should follow naming conventions");
        rule.Check(Architecture);
    }

    [Fact]
    public void Queries_ShouldEndWithQuery()
    {
        var rule = Classes().That().AreAssignableTo(typeof(IQuery<>))
            .Should().HaveNameEndingWith("Query")
            .Because("CQRS Queries should follow naming conventions");
        rule.Check(Architecture);
    }

    [Fact]
    public void Handlers_ShouldEndWithHandler()
    {
        var rule = Classes().That().ResideInNamespaceMatching(".*Handlers.*")
            .Should().HaveNameEndingWith("Handler")
            .Because("CQRS Handlers should follow naming conventions");
        rule.Check(Architecture);
    }

    [Fact]
    public void Dtos_ShouldEndWithDto()
    {
        var rule = Classes().That().ResideInNamespaceMatching(".*DTOs.*")
            .Should().HaveNameEndingWith("Dto")
            .Because("Data Transfer Objects should follow naming conventions");
        rule.Check(Architecture);
    }
}
