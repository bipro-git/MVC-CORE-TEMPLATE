using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using MVCtemplate.Infrastructure.Data;

namespace MVCtemplate.Web.Services;

public class DatabaseHealthCheck : IHealthCheck
{
    private readonly AppDbContext _context;

    public DatabaseHealthCheck(AppDbContext context)
    {
        _context = context;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.Database.CanConnectAsync(cancellationToken);
            return HealthCheckResult.Healthy("Database connection is healthy");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Database connection failed", ex);
        }
    }
}

public class MemoryHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var memory = GC.GetTotalMemory(false);
        var memoryInMB = memory / 1024 / 1024;
        
        if (memoryInMB > 1000) // Alert if memory usage > 1GB
        {
            return Task.FromResult(HealthCheckResult.Degraded($"High memory usage: {memoryInMB}MB"));
        }
        
        return Task.FromResult(HealthCheckResult.Healthy($"Memory usage: {memoryInMB}MB"));
    }
}
