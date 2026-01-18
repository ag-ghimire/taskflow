using MediatR;
using TaskFlow.Persistence;
using TaskFlow.Messaging;
using TaskFlow.Users.Commands;
using TaskFlow.Users.Queries;
using TaskFlow.Users.Domain.Entities;
using TaskFlow.Projects.Commands;
using TaskFlow.Projects.Queries;
using TaskFlow.Projects.Domain.Entities;
using TaskFlow.Tasks.Commands;
using TaskFlow.Tasks.Queries;
using TaskFlow.Tasks.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add Aspire service defaults (health checks, telemetry, etc.)
builder.AddServiceDefaults();

// Add services to the container
builder.Services.AddOpenApi();

// Configure SQLite database path
var dbPath = Path.Combine(Environment.CurrentDirectory, "taskflow.db");
var connectionString = $"Data Source={dbPath}";

// Add persistence layer with SQLite
builder.Services.AddPersistence(connectionString);

// Add messaging/event bus
builder.Services.AddMessaging();

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TaskFlow.Persistence.TaskFlowDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Health check endpoint for Aspire
app.MapDefaultEndpoints();

// ============================================
// API Endpoints - Organized by Module
// ============================================

// Users Module Endpoints
var usersApi = app.MapGroup("/api/users").WithTags("Users");

usersApi.MapGet("/", async (IMediator mediator, bool? activeOnly) =>
{
    var result = await mediator.Send(new GetAllUsersQuery(activeOnly));
    return Results.Ok(result);
}).WithName("GetAllUsers");

usersApi.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
{
    var result = await mediator.Send(new GetUserByIdQuery(id));
    return result is not null ? Results.Ok(result) : Results.NotFound();
}).WithName("GetUserById");

usersApi.MapPost("/", async (CreateUserRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new CreateUserCommand(request.Email, request.DisplayName, request.Role));
    return result.IsSuccess 
        ? Results.Created($"/api/users/{result.Value!.Id}", result.Value) 
        : Results.BadRequest(result.Error);
}).WithName("CreateUser");

// Projects Module Endpoints
var projectsApi = app.MapGroup("/api/projects").WithTags("Projects");

projectsApi.MapGet("/", async (IMediator mediator, ProjectStatus? status) =>
{
    var result = await mediator.Send(new GetAllProjectsQuery(status));
    return Results.Ok(result);
}).WithName("GetAllProjects");

projectsApi.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
{
    var result = await mediator.Send(new GetProjectByIdQuery(id));
    return result is not null ? Results.Ok(result) : Results.NotFound();
}).WithName("GetProjectById");

projectsApi.MapPost("/", async (CreateProjectRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new CreateProjectCommand(request.Name, request.OwnerId, request.StartDate, request.Description));
    return result.IsSuccess 
        ? Results.Created($"/api/projects/{result.Value!.Id}", result.Value) 
        : Results.BadRequest(result.Error);
}).WithName("CreateProject");

projectsApi.MapPost("/{id:guid}/milestones", async (Guid id, AddMilestoneRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new AddMilestoneCommand(id, request.Name, request.TargetDate));
    return result.IsSuccess ? Results.Ok(new { message = "Milestone added" }) : Results.BadRequest(result.Error);
}).WithName("AddMilestone");

projectsApi.MapPost("/{id:guid}/members", async (Guid id, AddMemberRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new AddProjectMemberCommand(id, request.UserId, request.Role));
    return result.IsSuccess ? Results.Ok(new { message = "Member added" }) : Results.BadRequest(result.Error);
}).WithName("AddProjectMember");

// Tasks Module Endpoints
var tasksApi = app.MapGroup("/api/tasks").WithTags("Tasks");

tasksApi.MapGet("/", async (IMediator mediator, Guid? projectId, Guid? assigneeId, TaskFlow.Tasks.Domain.Entities.TaskStatus? status) =>
{
    var result = await mediator.Send(new GetAllTasksQuery(projectId, assigneeId, status));
    return Results.Ok(result);
}).WithName("GetAllTasks");

tasksApi.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
{
    var result = await mediator.Send(new GetTaskByIdQuery(id));
    return result is not null ? Results.Ok(result) : Results.NotFound();
}).WithName("GetTaskById");

tasksApi.MapGet("/overdue", async (IMediator mediator) =>
{
    var result = await mediator.Send(new GetOverdueTasksQuery());
    return Results.Ok(result);
}).WithName("GetOverdueTasks");

tasksApi.MapPost("/", async (CreateTaskRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new CreateTaskCommand(
        request.Title, request.ProjectId, request.Priority, 
        request.Description, request.DueDate, request.EstimatedHours, request.ParentTaskId));
    return result.IsSuccess 
        ? Results.Created($"/api/tasks/{result.Value!.Id}", result.Value) 
        : Results.BadRequest(result.Error);
}).WithName("CreateTask");

tasksApi.MapPut("/{id:guid}/assign", async (Guid id, AssignTaskRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new AssignTaskCommand(id, request.AssigneeId));
    return result.IsSuccess ? Results.Ok(new { message = "Task assigned" }) : Results.BadRequest(result.Error);
}).WithName("AssignTask");

tasksApi.MapPut("/{id:guid}/status", async (Guid id, ChangeStatusRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new ChangeTaskStatusCommand(id, request.NewStatus));
    return result.IsSuccess ? Results.Ok(new { message = "Status updated" }) : Results.BadRequest(result.Error);
}).WithName("UpdateTaskStatus");

tasksApi.MapPost("/{id:guid}/comments", async (Guid id, AddCommentRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new AddTaskCommentCommand(id, request.AuthorId, request.Content));
    return result.IsSuccess ? Results.Ok(new { message = "Comment added" }) : Results.BadRequest(result.Error);
}).WithName("AddTaskComment");

tasksApi.MapPost("/{id:guid}/hours", async (Guid id, LogHoursRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new LogTaskHoursCommand(id, request.Hours));
    return result.IsSuccess ? Results.Ok(new { message = "Hours logged" }) : Results.BadRequest(result.Error);
}).WithName("LogTaskHours");

// AI Module Endpoints (stub - to be implemented in Phase 4)
var aiApi = app.MapGroup("/api/ai").WithTags("AI");
aiApi.MapGet("/predict/{taskId:guid}", (Guid taskId) => Results.Ok(new { taskId, prediction = "2 days", confidence = 0.85 })).WithName("PredictTaskCompletion");
aiApi.MapGet("/workload/{teamId:guid}", (Guid teamId) => Results.Ok(new { teamId, workload = "balanced" })).WithName("AnalyzeWorkload");
aiApi.MapGet("/suggest-assignee/{taskId:guid}", (Guid taskId) => Results.Ok(new { suggestion = "user-id" })).WithName("SuggestAssignee");

// Reporting Module Endpoints (stub - to be implemented later)
var reportsApi = app.MapGroup("/api/reports").WithTags("Reports");
reportsApi.MapGet("/projects/{id:guid}/summary", (Guid id) => Results.Ok(new { projectId = id, completion = 75 })).WithName("GetProjectSummary");
reportsApi.MapGet("/teams/{id:guid}/performance", (Guid id) => Results.Ok(new { teamId = id, velocity = 20 })).WithName("GetTeamPerformance");
reportsApi.MapGet("/analytics", () => Results.Ok(new { totalTasks = 100, completed = 75 })).WithName("GetAnalytics");
reportsApi.MapGet("/projects/{id:guid}/burndown", (Guid id) => Results.Ok(new { projectId = id, data = Array.Empty<object>() })).WithName("GetBurndownChart");

app.Run();

// Request DTOs
public record CreateUserRequest(string Email, string DisplayName, UserRole Role = UserRole.Developer);
public record CreateProjectRequest(string Name, Guid OwnerId, DateTime StartDate, string? Description = null);
public record CreateTaskRequest(
    string Title, Guid ProjectId, Priority Priority = Priority.Medium, 
    string? Description = null, DateTime? DueDate = null, int EstimatedHours = 0, Guid? ParentTaskId = null);
public record AddMilestoneRequest(string Name, DateTime TargetDate);
public record AddMemberRequest(Guid UserId, ProjectRole Role);
public record AssignTaskRequest(Guid? AssigneeId);
public record ChangeStatusRequest(TaskFlow.Tasks.Domain.Entities.TaskStatus NewStatus);
public record AddCommentRequest(Guid AuthorId, string Content);
public record LogHoursRequest(int Hours);

// Make Program class accessible for integration tests
public partial class Program { }

