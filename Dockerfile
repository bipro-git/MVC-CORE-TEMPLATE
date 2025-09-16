# Use the official .NET 8.0 runtime as base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Use the official .NET 8.0 SDK for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["MVCtemplate.Web/MVCtemplate.Web.csproj", "MVCtemplate.Web/"]
COPY ["MVCtemplate.Application/MVCtemplate.Application.csproj", "MVCtemplate.Application/"]
COPY ["MVCtemplate.Infrastructure/MVCtemplate.Infrastructure.csproj", "MVCtemplate.Infrastructure/"]
COPY ["MVCtemplate.Core/MVCtemplate.Core.csproj", "MVCtemplate.Core/"]

# Restore dependencies
RUN dotnet restore "MVCtemplate.Web/MVCtemplate.Web.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/MVCtemplate.Web"
RUN dotnet build "MVCtemplate.Web.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "MVCtemplate.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Create final runtime image
FROM base AS final
WORKDIR /app

# Create logs directory
RUN mkdir -p /app/logs

# Copy published application
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:80

# Create non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost/health || exit 1

ENTRYPOINT ["dotnet", "MVCtemplate.Web.dll"]
