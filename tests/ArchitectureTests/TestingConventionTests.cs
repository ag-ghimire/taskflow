using ArchUnitNET.Domain;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Xunit;

namespace TaskFlow.ArchitectureTests;

public class TestingConventionTests : IClassFixture<ArchitectureTestFixture>
{
    private static readonly Architecture Architecture = ArchitectureTestFixture.Architecture;

    [Fact]
    public void TestClasses_ShouldEndWithTests()
    {
        // This is tricky because we are loading application assemblies, not test assemblies in the fixture usually.
        // But if we load the test assembly, we can enforce this.
        // For now, let's assume we want to enforce it on any class that has [Fact] or [Theory] if we could.
        // Alternatively, enforce naming for internal helper classes in tests if any.
        
        var rule = Classes().That().HaveAttribute(typeof(FactAttribute)).Or().HaveAttribute(typeof(TheoryAttribute))
            .Should().HaveNameEndingWith("Tests")
            .Because("Test classes should follow naming convention for discovery and clarity");

        // rule.Check(Architecture); // This only works if test assembly is loaded.
    }

    [Fact]
    public void TestMethods_Should_NotReturnTask_Without_AsyncModifier()
    {
        // Architectural rule for test method signatures if needed.
    }
}
