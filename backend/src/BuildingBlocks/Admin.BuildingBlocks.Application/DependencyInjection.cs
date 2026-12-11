using System.Reflection;
using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Application.Behaviors;
using Admin.BuildingBlocks.Application.Messaging;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Admin.BuildingBlocks.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the in-process CQRS pipeline and scans the given module assemblies
    /// for request handlers, validators and domain event handlers.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services, params Assembly[] moduleAssemblies)
    {
        services.AddScoped<ISender, Sender>();

        // Order matters: first registered = outermost.
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddValidatorsFromAssemblies(moduleAssemblies, includeInternalTypes: true);

        foreach (var assembly in moduleAssemblies)
        {
            RegisterHandlers(services, assembly);
        }

        return services;
    }

    private static void RegisterHandlers(IServiceCollection services, Assembly assembly)
    {
        var handlerTypes = assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false });

        foreach (var type in handlerTypes)
        {
            foreach (var @interface in type.GetInterfaces().Where(i => i.IsGenericType))
            {
                var definition = @interface.GetGenericTypeDefinition();
                if (definition == typeof(IRequestHandler<,>) || definition == typeof(IDomainEventHandler<>))
                {
                    services.AddScoped(@interface, type);
                }
            }
        }
    }
}
