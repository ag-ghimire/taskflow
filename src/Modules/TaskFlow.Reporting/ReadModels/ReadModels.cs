namespace TaskFlow.Reporting.ReadModels;

/// <summary>
/// Read model for project summary dashboard
/// </summary>
public record ProjectSummaryReadModel(
    Guid ProjectId,
    string Name,
    string Status,
    int TotalTasks,
    int CompletedTasks,
    int InProgressTasks,
    int OverdueTasks,
    double CompletionPercentage,
    DateTime? StartDate,
    DateTime? EndDate,
    DateTime? LastActivityDate);

/// <summary>
/// Read model for team performance metrics
/// </summary>
public record TeamPerformanceReadModel(
    Guid TeamId,
    string TeamName,
    int MemberCount,
    int TotalCompletedTasks,
    int TotalTasksThisMonth,
    double AverageTaskCompletionDays,
    double OnTimeCompletionRate,
    IReadOnlyList<TopPerformer> TopPerformers);

/// <summary>
/// Top performer record
/// </summary>
public record TopPerformer(
    Guid UserId,
    string DisplayName,
    int CompletedTasks,
    double AverageCompletionTime);

/// <summary>
/// Read model for task analytics
/// </summary>
public record TaskAnalyticsReadModel(
    int TotalTasks,
    int TodoCount,
    int InProgressCount,
    int CompletedCount,
    int BlockedCount,
    int OverdueCount,
    IReadOnlyDictionary<string, int> TasksByPriority,
    IReadOnlyList<DailyTaskMetric> DailyMetrics);

/// <summary>
/// Daily task metrics for trending
/// </summary>
public record DailyTaskMetric(
    DateTime Date,
    int Created,
    int Completed,
    int InProgress);

/// <summary>
/// Read model for burndown chart data
/// </summary>
public record BurndownChartData(
    Guid ProjectId,
    DateTime StartDate,
    DateTime EndDate,
    IReadOnlyList<BurndownDataPoint> DataPoints);

/// <summary>
/// Individual burndown data point
/// </summary>
public record BurndownDataPoint(
    DateTime Date,
    int TotalEstimatedHours,
    int RemainingHours,
    int IdealRemainingHours);
