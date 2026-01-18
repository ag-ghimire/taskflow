using TaskFlow.Reporting.ReadModels;

namespace TaskFlow.Reporting.Queries;

/// <summary>
/// Query interface for project reports
/// </summary>
public interface IProjectReportQuery
{
    Task<ProjectSummaryReadModel?> GetProjectSummaryAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectSummaryReadModel>> GetAllProjectSummariesAsync(CancellationToken cancellationToken = default);
    Task<BurndownChartData?> GetBurndownChartAsync(Guid projectId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Query interface for team reports
/// </summary>
public interface ITeamReportQuery
{
    Task<TeamPerformanceReadModel?> GetTeamPerformanceAsync(Guid teamId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TeamPerformanceReadModel>> GetAllTeamPerformancesAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Query interface for task analytics
/// </summary>
public interface ITaskAnalyticsQuery
{
    Task<TaskAnalyticsReadModel> GetOverallAnalyticsAsync(CancellationToken cancellationToken = default);
    Task<TaskAnalyticsReadModel> GetProjectAnalyticsAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<TaskAnalyticsReadModel> GetUserAnalyticsAsync(Guid userId, CancellationToken cancellationToken = default);
}
