using Microsoft.EntityFrameworkCore;
using MoneyTransfer.Application;
using MoneyTransfer.Infrastructure;
using MoneyTransfer.Infrastructure.Persistence;
using MoneyTransfer.Infrastructure.Persistence.Seeds;
using MoneyTransfer.WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ── Service Registrations ────────────────────────────────────────────────────
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Money Transfer API",
        Version     = "v1",
        Description = "A simulated money transfer service built with Clean Architecture."
    });
});

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()));

// Health check endpoint (used by Docker Compose depends_on)
builder.Services.AddHealthChecks();

var app = builder.Build();

// ── Auto-apply EF Core Migrations & Seed ─────────────────────────────────────
await ApplyMigrationsWithRetryAsync(app);

// ── Middleware Pipeline ───────────────────────────────────────────────────────
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Docker"))
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Money Transfer API v1"));
}

app.UseCors();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// ── Migration helper with exponential-backoff retry ──────────────────────────
static async Task ApplyMigrationsWithRetryAsync(WebApplication app)
{
    const int MaxRetries   = 10;
    const int DelayMs      = 5_000;

    using var scope = app.Services.CreateScope();
    var db     = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    for (int attempt = 1; attempt <= MaxRetries; attempt++)
    {
        try
        {
            logger.LogInformation(
                "Applying EF Core migrations (attempt {Attempt}/{Max})...", attempt, MaxRetries);

            // MigrateAsync() is idempotent — safely skips already-applied migrations
            await db.Database.MigrateAsync();
            logger.LogInformation("✅ Migrations applied successfully.");

            await DataSeeder.SeedAsync(db, logger);
            return;
        }
        catch (Exception ex) when (attempt < MaxRetries)
        {
            logger.LogWarning(ex,
                "Migration attempt {Attempt} failed. Retrying in {Delay}ms...", attempt, DelayMs);
            await Task.Delay(DelayMs);
        }
    }

    throw new InvalidOperationException(
        $"Failed to apply EF Core migrations after {MaxRetries} attempts.");
}
