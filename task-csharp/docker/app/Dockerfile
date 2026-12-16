# task-csharp Dockerfile — Azure Functions isolated worker (.NET 9)
# Multi-stage build: build -> runtime
# Using Debian-based images for better preview support

# ──────────────────────────────────────────────
# Build stage
# ──────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Install system dependencies for SQLite
RUN apt-get update && apt-get install -y --no-install-recommends \
    sqlite3 \
    libsqlite3-0 \
    && rm -rf /var/lib/apt/lists/*

# Copy solution and project files first (layer caching)
COPY TaskCSharp.sln .
COPY global.json .
COPY src/Core/TaskCSharp.Core.csproj src/Core/
COPY src/Modules/Users/TaskCSharp.Modules.Users.csproj src/Modules/Users/
COPY src/Modules/Tasks/TaskCSharp.Modules.Tasks.csproj src/Modules/Tasks/
COPY src/Modules/GraphQl/TaskCSharp.Modules.GraphQl.csproj src/Modules/GraphQl/
COPY src/Modules/Shared/TaskCSharp.Modules.Shared.csproj src/Modules/Shared/
COPY src/Modules/Mailer/TaskCSharp.Modules.Mailer.csproj src/Modules/Mailer/
COPY src/Modules/Devops/TaskCSharp.Modules.Devops.csproj src/Modules/Devops/
COPY src/Modules/Open/TaskCSharp.Modules.Open.csproj src/Modules/Open/
COPY src/Console/TaskCSharp.Console.csproj src/Console/
COPY tests/TaskCSharp.Tests.csproj tests/
COPY TaskCSharp.csproj .

# Restore dependencies (cached layer)
RUN dotnet restore TaskCSharp.sln

# Copy all source code
COPY src/ src/
COPY tests/ tests/
COPY database/ database/
COPY Program.cs .
COPY host.json .
COPY docker/app/entrypoint.sh /app/entrypoint.sh

# Publish the Functions project
RUN dotnet publish TaskCSharp.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    --self-contained false

# Publish the Console project (for migrations)
RUN dotnet publish src/Console/TaskCSharp.Console.csproj \
    --configuration Release \
    --output /app/console \
    --no-restore \
    --self-contained false

# ──────────────────────────────────────────────
# Runtime stage
# ──────────────────────────────────────────────
# Test stage: docker build --target test -f docker/app/Dockerfile .
FROM build AS test
ARG TEST_FILTER=""
RUN if [ -n "$TEST_FILTER" ]; then dotnet test tests/TaskCSharp.Tests.csproj --no-restore --filter "$TEST_FILTER"; else dotnet test tests/TaskCSharp.Tests.csproj --no-restore; fi

FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated9.0 AS runtime

WORKDIR /app

# Install runtime dependencies
RUN apt-get update && apt-get install -y --no-install-recommends \
    sqlite3 \
    libsqlite3-0 \
    tzdata \
    curl \
    jq \
    postfix \
    && rm -rf /var/lib/apt/lists/*

# Create non-root user (matching PHP www-data UID/GID = 82)
# Debian-based images already have www-data:82, ensure it exists and set up dirs
RUN mkdir -p /app/data /app/logs /home/site/wwwroot && \
    chown -R www-data:www-data /app /home/site/wwwroot

# Copy published Functions app to the Azure Functions script root
COPY --from=build --chown=www-data:www-data /app/publish /home/site/wwwroot

# Copy console app (for migrations)
COPY --from=build --chown=www-data:www-data /app/console /app/console

# Copy launchers (bin/api, bin/console)
COPY --chown=www-data:www-data bin/api bin/console /app/bin/
RUN sed -i 's/\r$//' /app/bin/api /app/bin/console && chmod +x /app/bin/api /app/bin/console

# Copy entrypoint script
COPY --from=build --chown=www-data:www-data /app/entrypoint.sh /app/entrypoint.sh
RUN chmod +x /app/entrypoint.sh

# Copy migrations next to the console binary (AppContext.BaseDirectory)
COPY --chown=www-data:www-data database/migrations /app/console/database/migrations

# Switch to non-root user
USER www-data

# Environment
ENV ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    TZ=UTC

# Expose HTTP port (Functions default)
EXPOSE 80

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=15s --retries=3 \
    CMD curl -sf http://localhost:80/health || exit 1

# Entry point
ENTRYPOINT ["/app/entrypoint.sh"]