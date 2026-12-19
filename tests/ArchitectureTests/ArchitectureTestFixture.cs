using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using TaskFlow.Shared.Domain;
using TaskFlow.Users.Domain.Entities;
using TaskFlow.Projects.Domain.Entities;
using TaskFlow.Tasks.Domain.Entities;
using TaskFlow.AI.Services;
using TaskFlow.Reporting.ReadModels;
using TaskFlow.Persistence;
using TaskFlow.Messaging;

namespace TaskFlow.ArchitectureTests;

public class ArchitectureTestFixture
{
    public static readonly System.Reflection.Assembly ServiceDefaultsAssembly =
        typeof(Microsoft.Extensions.Hosting.Extensions).Assembly;

    public static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(BaseEntity).Assembly,
            typeof(User).Assembly,
            typeof(Project).Assembly,
            typeof(TaskItem).Assembly,
            typeof(ITaskPredictionService).Assembly,
            typeof(ProjectSummaryReadModel).Assembly,
            typeof(TaskFlowDbContext).Assembly,
            typeof(IEventBus).Assembly,
            ServiceDefaultsAssembly
        )
        .Build();
}
