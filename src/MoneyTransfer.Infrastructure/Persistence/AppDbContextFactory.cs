using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MoneyTransfer.Infrastructure.Persistence;

/// <summary>
/// Design-time factory for EF Core tooling (migrations, scaffolding).
/// Allows `dotnet ef migrations add` to run without a live SQL Server connection.
/// EF Core CLI discovers this class automatically — it is NEVER used at runtime.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Design-time only connection string — used solely by EF Core CLI tooling.
        // At runtime the real connection string comes from environment variables
        // injected by Docker Compose or appsettings.json.
        const string designTimeConnection =
            "Server=localhost,1433;Database=MoneyTransferDb;" +
            "User Id=sa;Password=YourStr0ng!Password;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(designTimeConnection);

        return new AppDbContext(optionsBuilder.Options);
    }
}
