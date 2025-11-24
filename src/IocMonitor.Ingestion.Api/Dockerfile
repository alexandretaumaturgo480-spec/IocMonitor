# Use the official .NET 10 runtime as base image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Use the SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution file
COPY ["IotMonitorChallange.sln", "."]

# Copy project files
COPY ["src/IocMonitor.Ingestion.Api/IocMonitor.Ingestion.Api.csproj", "src/IocMonitor.Ingestion.Api/"]
COPY ["src/IocMonitor.Domain/IocMonitor.Domain.csproj", "src/IocMonitor.Domain/"]
COPY ["src/IocMonitor.Application/IocMonitor.Application.csproj", "src/IocMonitor.Application/"]
COPY ["src/IocMonitor.Infrastructure/IocMonitor.Infrastructure.csproj", "src/IocMonitor.Infrastructure/"]
COPY ["src/IocMonitor.IoC/IocMonitor.IoC.csproj", "src/IocMonitor.IoC/"]

# Restore dependencies
RUN dotnet restore "src/IocMonitor.Ingestion.Api/IocMonitor.Ingestion.Api.csproj"

# Copy the source code
COPY . .

# Build the application
WORKDIR "/src/src/IocMonitor.Ingestion.Api"
RUN dotnet build "IocMonitor.Ingestion.Api.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "IocMonitor.Ingestion.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

ENTRYPOINT ["dotnet", "IocMonitor.Ingestion.Api.dll"]