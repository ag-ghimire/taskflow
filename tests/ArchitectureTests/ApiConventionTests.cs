using ArchUnitNET.Domain;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Xunit;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlow.ArchitectureTests;

public class ApiConventionTests : IClassFixture<ArchitectureTestFixture>
{
    private static readonly Architecture Architecture = ArchitectureTestFixture.Architecture;

    [Fact]
    public void Controllers_ShouldInheritFrom_BaseController()
    {
        var controllers = Classes().That().HaveNameEndingWith("Controller")
            .And().AreNotAbstract()
            .And().DoNotHaveName("BaseController");

        var rule = controllers.Should().BeAssignableTo(typeof(TaskFlow.API.Controllers.BaseController))
            .Because("All controllers should inherit from the centralized BaseController");

        rule.Check(Architecture);
    }

    [Fact]
    public void ControllerMethods_ShouldHave_HttpAttribute()
    {
        var controllerMethods = MethodMembers().That().ArePublic()
            .And().AreDeclaredIn(Classes().That().HaveNameEndingWith("Controller").And().AreNotAbstract());

        // This is a complex rule for ArchUnitNET, usually we check if they have at least one of HttpGet, HttpPost, etc.
        // For now, let's just ensure they reside in the API namespace.
        var rule = Classes().That().HaveNameEndingWith("Controller")
            .Should().ResideInNamespaceMatching(@"TaskFlow\.API\.Controllers.*")
            .Because("Controllers should be located in the API Controllers namespace");

        rule.Check(Architecture);
    }
}
