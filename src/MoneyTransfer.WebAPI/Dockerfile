# =============================================================================
# Stage 1 — Restore & Build
# =============================================================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files first for optimal Docker layer caching
COPY ["src/MoneyTransfer.Domain/MoneyTransfer.Domain.csproj",                "src/MoneyTransfer.Domain/"]
COPY ["src/MoneyTransfer.Application/MoneyTransfer.Application.csproj",       "src/MoneyTransfer.Application/"]
COPY ["src/MoneyTransfer.Infrastructure/MoneyTransfer.Infrastructure.csproj", "src/MoneyTransfer.Infrastructure/"]
COPY ["src/MoneyTransfer.WebAPI/MoneyTransfer.WebAPI.csproj",                 "src/MoneyTransfer.WebAPI/"]

RUN dotnet restore "src/MoneyTransfer.WebAPI/MoneyTransfer.WebAPI.csproj"

# Copy the full source and publish
COPY . .
RUN dotnet publish "src/MoneyTransfer.WebAPI/MoneyTransfer.WebAPI.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# =============================================================================
# Stage 2 — Lean Runtime Image
# =============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install curl (used by the Docker health check)
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Migrations are applied programmatically in Program.cs (ApplyMigrationsWithRetryAsync).
# No separate entrypoint script is required.
ENTRYPOINT ["dotnet", "MoneyTransfer.WebAPI.dll"]
