# =========================
# Build stage
# =========================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Copy solution file
COPY Watchdog.sln .

# Copy project files (improves restore cache)
COPY src/Watchdog.Api/Watchdog.Api.csproj src/Watchdog.Api/
COPY src/Watchdog.Application/Watchdog.Application.csproj src/Watchdog.Application/
COPY src/Watchdog.Domain/Watchdog.Domain.csproj src/Watchdog.Domain/
COPY src/Watchdog.Infrastructure/Watchdog.Infrastructure.csproj src/Watchdog.Infrastructure/

# Restore dependencies
RUN dotnet restore src/Watchdog.Api/Watchdog.Api.csproj

# Copy the full source
COPY . .

# Publish ONLY the API
RUN dotnet publish src/Watchdog.Api/Watchdog.Api.csproj \
    -c Release \
    -o /app/publish


# =========================
# Runtime stage
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN addgroup --system appgroup \
    && adduser --system appuser --ingroup appgroup
USER appuser

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Watchdog.Api.dll"]
