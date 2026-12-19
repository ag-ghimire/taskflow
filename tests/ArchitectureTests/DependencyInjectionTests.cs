using ArchUnitNET.Domain;
using ArchUnitNET.Fluent.Syntax.Elements.Members.FieldMembers;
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
        static GivenFieldMembersConjunction ServiceFields() =>
            FieldMembers().That().AreDeclaredIn(Classes().That().HaveNameEndingWith("Service"));

        ServiceFields().Should().BePrivate()
            .Because("Injected dependencies should be encapsulated as private fields")
            .WithoutRequiringPositiveResults()
            .Check(Architecture);

        ServiceFields().Should().BeImmutable()
            .Because("Injected dependencies should be readonly")
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Fact]
    public void Constructors_InServices_ShouldBePublic()
    {
        var serviceConstructors = MethodMembers().That().AreConstructors().And().AreDeclaredIn(Classes().That().HaveNameEndingWith("Service"));
        
        var rule = serviceConstructors.Should().BePublic()
            .Because("Services need public constructors for dependency injection")
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }
}
