using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Infrastructure.DomainEvents;
using Admin.BuildingBlocks.Infrastructure.Persistence;
using Admin.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Admin.BuildingBlocks.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureBuildingBlocks(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabaseOptions(configuration);
        services.AddSingleton(TimeProvider.System);
        services.AddMemoryCache();

        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<ITenantContextSetter>(sp => sp.GetRequiredService<TenantContext>());

        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<DispatchDomainEventsInterceptor>();
        services.AddScoped<TenantWriteGuardInterceptor>();

        return services;
    }

    /// <summary>Interceptors every module DbContext should use.</summary>
    public static IEnumerable<IInterceptor> GetModuleInterceptors(this IServiceProvider serviceProvider) =>
    [
        serviceProvider.GetRequiredService<TenantWriteGuardInterceptor>(),
        serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>(),
    ];
}
