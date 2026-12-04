# ==============================================================================
# ENTERPRISE MULTI-TENANT LMS — BACKEND PRODUCTION DOCKERFILE
# Multi-Stage Build (.NET 9.0 SDK -> ASP.NET Core 9.0 Alpine Runtime)
# ==============================================================================

# STAGE 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files for layer caching
COPY LMS.sln ./
COPY src/Host/LMS.Api/LMS.Api.csproj src/Host/LMS.Api/
COPY src/BuildingBlocks/BuildingBlocks.Common/BuildingBlocks.Common.csproj src/BuildingBlocks/BuildingBlocks.Common/
COPY src/BuildingBlocks/BuildingBlocks.Contracts/BuildingBlocks.Contracts.csproj src/BuildingBlocks/BuildingBlocks.Contracts/
COPY src/BuildingBlocks/BuildingBlocks.Domain/BuildingBlocks.Domain.csproj src/BuildingBlocks/BuildingBlocks.Domain/
COPY src/BuildingBlocks/BuildingBlocks.Application/BuildingBlocks.Application.csproj src/BuildingBlocks/BuildingBlocks.Application/
COPY src/BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj src/BuildingBlocks/BuildingBlocks.Infrastructure/
COPY src/BuildingBlocks/BuildingBlocks.Authorization/BuildingBlocks.Authorization.csproj src/BuildingBlocks/BuildingBlocks.Authorization/
COPY src/BuildingBlocks/BuildingBlocks.MultiTenancy/BuildingBlocks.MultiTenancy.csproj src/BuildingBlocks/BuildingBlocks.MultiTenancy/
COPY src/BuildingBlocks/BuildingBlocks.Messaging/BuildingBlocks.Messaging.csproj src/BuildingBlocks/BuildingBlocks.Messaging/
COPY src/BuildingBlocks/BuildingBlocks.Observability/BuildingBlocks.Observability.csproj src/BuildingBlocks/BuildingBlocks.Observability/

# Restore dependencies
RUN dotnet restore src/Host/LMS.Api/LMS.Api.csproj

# Copy all source code
COPY src/ src/

# Build and Publish in Release mode
WORKDIR /src/src/Host/LMS.Api
RUN dotnet publish LMS.Api.csproj -c Release -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# STAGE 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS runtime
WORKDIR /app

# Install curl for health check
RUN apk add --no-cache curl tzdata

# Set Environment Variables
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# Create non-root user and group
RUN addgroup -g 1000 -S lmsgroup && \
    adduser -u 1000 -S lmsuser -G lmsgroup

# Copy build artifacts
COPY --from=build /app/publish .

# Set file permissions for non-root execution
RUN chown -R lmsuser:lmsgroup /app
USER lmsuser

# Expose API port
EXPOSE 8080

# Health Check against ASP.NET Core Health Endpoint
HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
  CMD curl -f http://localhost:8080/health/live || exit 1

ENTRYPOINT ["dotnet", "LMS.Api.dll"]
