var builder = DistributedApplication.CreateBuilder(args);

// Add the API service with Aspire orchestration
var api = builder.AddProject<Projects.TaskFlow_API>("taskflow-api");

builder.Build().Run();
