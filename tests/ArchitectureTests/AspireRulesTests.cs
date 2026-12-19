using ArchUnitNET.Domain;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Xunit;

namespace TaskFlow.ArchitectureTests;

public class AspireRulesTests : IClassFixture<ArchitectureTestFixture>
{
    private static readonly Architecture Architecture = ArchitectureTestFixture.Architecture;

    [Fact]
    public void ServiceDefaults_ShouldNotDependOn_FunctionalModules()
    {
        var serviceDefaultsTypes = Types().That().ResideInAssembly(ArchitectureTestFixture.ServiceDefaultsAssembly);
        var functionalModuleTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\.(Users|Projects|Tasks|AI|Reporting)\..*");

        var rule = serviceDefaultsTypes.Should().NotDependOnAny(functionalModuleTypes)
            .Because("ServiceDefaults should be generic and not depend on specific business modules");

        rule.Check(Architecture);
    }

    [Fact]
    public void AppHost_ShouldOnlyBeReferencedBy_TestsOrEntryPoints()
    {
        // AppHost should not be a dependency of any library
        var allLibTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\..*")
            .And().DoNotResideInNamespaceMatching(@"TaskFlow\.AppHost.*")
            .And().DoNotResideInNamespaceMatching(@"TaskFlow\.ArchitectureTests.*");

        var appHostTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\.AppHost.*");

        var rule = allLibTypes.Should().NotDependOnAny(appHostTypes)
            .Because("Orchestration project (AppHost) should not be referenced by business or infrastructure libraries");

        rule.Check(Architecture);
    }
}
