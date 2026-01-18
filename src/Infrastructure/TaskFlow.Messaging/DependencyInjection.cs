using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Users.Commands;
using TaskFlow.Projects.Commands;
using TaskFlow.Tasks.Commands;

namespace TaskFlow.Messaging;

public static class DependencyInjection
{
    public static IServiceCollection AddMessaging(this IServiceCollection services)
    {
        services.AddMediatR(cfg => 
        {
            // Register handlers from all module assemblies
            cfg.RegisterServicesFromAssemblyContaining<MediatREventBus>();
            cfg.RegisterServicesFromAssemblyContaining<CreateUserCommand>();
            cfg.RegisterServicesFromAssemblyContaining<CreateProjectCommand>();
            cfg.RegisterServicesFromAssemblyContaining<CreateTaskCommand>();
        });

        services.AddScoped<IEventBus, MediatREventBus>();

        return services;
    }
}

