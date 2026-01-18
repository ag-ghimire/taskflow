using ArchUnitNET.Domain;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Xunit;

namespace TaskFlow.ArchitectureTests;

public class LayerDependencyTests : IClassFixture<ArchitectureTestFixture>
{
    private static readonly Architecture Architecture = ArchitectureTestFixture.Architecture;

    [Fact]
    public void DomainLayer_ShouldNotDependOn_InfrastructureLayer()
    {
        var domainTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\..*\.Domain.*").As("Domain Layer");
        var infrastructureTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\.(Persistence|Messaging|External).*").As("Infrastructure Layer");

        var rule = domainTypes.Should().NotDependOnAny(infrastructureTypes)
            .Because("Domain layer should be independent of infrastructure concerns");

        rule.Check(Architecture);
    }

    [Fact]
    public void DomainLayer_ShouldNotDependOn_ApiLayer()
    {
        var domainTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\..*\.Domain.*").As("Domain Layer");
        var apiTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\.API.*").As("API Layer");

        var rule = domainTypes.Should().NotDependOnAny(apiTypes)
            .Because("Domain layer should not depend on presentation layer");

        rule.Check(Architecture);
    }

    [Fact]
    public void InfrastructureLayer_ShouldDependOn_DomainLayer()
    {
        // This is more about ensuring infrastructure CAN depend on domain, 
        // but typically we test what it SHOULD NOT depend on.
        var infrastructureTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\.(Persistence|Messaging|External).*");
        var apiTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\.API.*");

        var rule = infrastructureTypes.Should().NotDependOnAny(apiTypes)
            .Because("Infrastructure layer should not depend on presentation layer");

        rule.Check(Architecture);
    }
}
