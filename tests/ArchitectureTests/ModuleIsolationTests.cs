using System.Collections.Generic;
using System.Linq;
using ArchUnitNET.Domain;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Xunit;

namespace TaskFlow.ArchitectureTests;

public class ModuleIsolationTests : IClassFixture<ArchitectureTestFixture>
{
    private static readonly Architecture Architecture = ArchitectureTestFixture.Architecture;
    private static readonly string[] Modules = { "Users", "Projects", "Tasks", "AI", "Reporting" };

    [Fact]
    public void Modules_ShouldBeIsolated_FromEachOther()
    {
        foreach (var module in Modules)
        {
            var otherModules = Modules.Where(m => m != module).ToList();
            var currentModuleTypes = Types().That().ResideInNamespaceMatching($@"TaskFlow\.{module}\..*").As($"{module} Module");
            var otherModuleTypes = Types().That().ResideInNamespaceMatching($@"TaskFlow\.({string.Join("|", otherModules)})\..*").As("Other Modules");

            var rule = currentModuleTypes.Should().NotDependOnAny(otherModuleTypes)
                .Because($"Module {module} should be isolated and communicate via shared kernel or events");

            rule.Check(Architecture);
        }
    }

    [Fact]
    public void Modules_ShouldNotDependOn_AppHost()
    {
        var moduleTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\.(Users|Projects|Tasks|AI|Reporting)\..*");
        var appHostTypes = Types().That().ResideInNamespaceMatching(@"TaskFlow\.AppHost.*");

        var rule = moduleTypes.Should().NotDependOnAny(appHostTypes)
            .Because("Functional modules should not depend on the orchestrator");

        rule.Check(Architecture);
    }
}
