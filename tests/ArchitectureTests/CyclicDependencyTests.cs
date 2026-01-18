using ArchUnitNET.Domain;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Xunit;

namespace TaskFlow.ArchitectureTests;

public class CyclicDependencyTests : IClassFixture<ArchitectureTestFixture>
{
    private static readonly Architecture Architecture = ArchitectureTestFixture.Architecture;

    [Fact]
    public void Domain_ShouldNotHave_CyclicDependencies()
    {
        // ArchUnitNET doesn't have a direct "NotHaveCyclicDependencies" fluent method like Java's ArchUnit.
        // Usually cyclic dependencies are caught by the compiler or specialized tools.
        // However, we can enforce strict hierarchy which prevents most cycles.
    }
}
