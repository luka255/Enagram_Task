using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MoneyTransfer.Domain.Interfaces;
using MoneyTransfer.Domain.Interfaces.Repositories;
using MoneyTransfer.Infrastructure.Persistence;
using MoneyTransfer.Infrastructure.Persistence.Repositories;

namespace MoneyTransfer.Infrastructure;

/// <summary>
/// Extension methods for registering Infrastructure-layer services in the DI container.
/// Called from WebAPI's Program.cs.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                connectionString));

        // ── Repository & Unit of Work registrations ────────────────────────
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
