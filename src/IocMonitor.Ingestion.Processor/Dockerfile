# Use the official .NET 10 runtime as base image
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
WORKDIR /app

# Use the SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution file
COPY ["IotMonitorChallange.sln", "."]

# Copy project files
COPY ["src/IocMonitor.Ingestion.Processor/IocMonitor.Ingestion.Processor.csproj", "src/IocMonitor.Ingestion.Processor/"]
COPY ["src/IocMonitor.Domain/IocMonitor.Domain.csproj", "src/IocMonitor.Domain/"]
COPY ["src/IocMonitor.Application/IocMonitor.Application.csproj", "src/IocMonitor.Application/"]
COPY ["src/IocMonitor.Infrastructure/IocMonitor.Infrastructure.csproj", "src/IocMonitor.Infrastructure/"]
COPY ["src/IocMonitor.IoC/IocMonitor.IoC.csproj", "src/IocMonitor.IoC/"]

# Restore dependencies
RUN dotnet restore "src/IocMonitor.Ingestion.Processor/IocMonitor.Ingestion.Processor.csproj"

# Copy the source code
COPY . .

# Build the application
WORKDIR "/src/src/IocMonitor.Ingestion.Processor"
RUN dotnet build "IocMonitor.Ingestion.Processor.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "IocMonitor.Ingestion.Processor.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "IocMonitor.Ingestion.Processor.dll"]