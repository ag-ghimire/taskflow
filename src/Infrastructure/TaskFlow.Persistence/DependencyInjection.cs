using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Persistence.Repositories;
using TaskFlow.Users.Domain.Repositories;
using TaskFlow.Projects.Domain.Repositories;
using TaskFlow.Tasks.Domain.Repositories;

namespace TaskFlow.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TaskFlowDbContext>(options =>
        {
            options.UseSqlite(connectionString);
            
            // Enable lazy loading proxies (optional)
            // options.UseLazyLoadingProxies();
            
            // Enable sensitive data logging in development
#if DEBUG
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
#endif
        });

        // Register repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITeamRepository, TeamRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();

        return services;
    }
}

