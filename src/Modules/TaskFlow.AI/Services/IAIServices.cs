namespace TaskFlow.AI.Services;

/// <summary>
/// Service for predicting task completion times based on historical data
/// </summary>
public interface ITaskPredictionService
{
    /// <summary>
    /// Predicts completion time for a task based on similar historical tasks
    /// </summary>
    Task<TaskPrediction> PredictCompletionTimeAsync(Guid taskId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Predicts which tasks are at risk of missing their deadlines
    /// </summary>
    Task<IReadOnlyList<RiskAssessment>> GetAtRiskTasksAsync(Guid projectId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Service for analyzing team workload and capacity
/// </summary>
public interface IWorkloadAnalyzer
{
    /// <summary>
    /// Analyzes current workload distribution across team members
    /// </summary>
    Task<WorkloadReport> AnalyzeTeamWorkloadAsync(Guid teamId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Identifies workload imbalances in a project
    /// </summary>
    Task<IReadOnlyList<WorkloadImbalance>> GetWorkloadImbalancesAsync(Guid projectId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Service for suggesting optimal task assignments
/// </summary>
public interface ISmartAssignmentService
{
    /// <summary>
    /// Suggests the best assignee for a task based on skills, availability, and workload
    /// </summary>
    Task<AssignmentSuggestion> SuggestAssigneeAsync(Guid taskId, Guid projectId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Task prediction result
/// </summary>
public record TaskPrediction(
    Guid TaskId,
    DateTime PredictedCompletionDate,
    double ConfidenceScore,
    int PredictedHours);

/// <summary>
/// Risk assessment for a task
/// </summary>
public record RiskAssessment(
    Guid TaskId,
    string Title,
    RiskLevel Level,
    string Reason,
    DateTime? DueDate);

/// <summary>
/// Workload report for a team
/// </summary>
public record WorkloadReport(
    Guid TeamId,
    int TotalTasks,
    int TotalEstimatedHours,
    IReadOnlyList<MemberWorkload> MemberWorkloads);

/// <summary>
/// Individual member workload
/// </summary>
public record MemberWorkload(
    Guid UserId,
    string DisplayName,
    int AssignedTasks,
    int EstimatedHours,
    double UtilizationPercentage);

/// <summary>
/// Workload imbalance detection
/// </summary>
public record WorkloadImbalance(
    Guid OverloadedUserId,
    Guid UnderutilizedUserId,
    int TaskCountDifference,
    string Suggestion);

/// <summary>
/// Assignment suggestion result
/// </summary>
public record AssignmentSuggestion(
    Guid TaskId,
    Guid SuggestedUserId,
    string UserDisplayName,
    double MatchScore,
    IReadOnlyList<string> MatchReasons);

/// <summary>
/// Risk level enumeration
/// </summary>
public enum RiskLevel
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}
