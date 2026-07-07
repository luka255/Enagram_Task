using Microsoft.Extensions.DependencyInjection;

namespace MoneyTransfer.Application;

/// <summary>
/// Extension methods for registering Application-layer services in the DI container.
/// Called from WebAPI's Program.cs.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // MediatR v12 — DI registration is built-in, no separate extension package needed.
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        return services;
    }
}
