using ArchUnitNET.Domain;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Xunit;

namespace TaskFlow.ArchitectureTests;

public class DependencyInjectionTests : IClassFixture<ArchitectureTestFixture>
{
    private static readonly Architecture Architecture = ArchitectureTestFixture.Architecture;

    [Fact]
    public void Fields_ShouldBePrivateAndReadOnly_InServices()
    {
        // Enforce that injected dependencies in classes ending with 'Service' are private and readonly
        // ArchUnitNET has limitations on inspecting field modifiers through the fluent API directly in some versions,
        // but we can check for non-private fields.

        var serviceFields = Fields().That().AreDeclaredIn(Classes().That().HaveNameEndingWith("Service"));
        
        var rule = serviceFields.Should().BePrivate().And().BeReadOnly()
            .Because("Injected dependencies should be encapsulated as private readonly fields");

        rule.Check(Architecture);
    }

    [Fact]
    public void Constructors_InServices_ShouldBePublic()
    {
        var serviceConstructors = MethodMembers().That().AreConstructors().And().AreDeclaredIn(Classes().That().HaveNameEndingWith("Service"));
        
        var rule = serviceConstructors.Should().BePublic()
            .Because("Services need public constructors for dependency injection");

        rule.Check(Architecture);
    }
}
