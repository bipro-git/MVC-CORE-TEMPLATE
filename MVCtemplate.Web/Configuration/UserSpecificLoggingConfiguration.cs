using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;
using System.Text;

namespace MVCtemplate.Web.Configuration;

public static class UserSpecificLoggingConfiguration
{
    public static LoggerConfiguration ConfigureUserSpecificLogging(this LoggerConfiguration config, string baseLogPath)
    {
        return config
            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(e => e.Properties.ContainsKey("UserId"))
                .MinimumLevel.Debug()
                .Enrich.FromLogContext()
                .WriteTo.Map(
                    keyPropertyName: "UserId",
                    defaultKey: "anonymous",
                    configure: (userId, wt) => wt.File(
                        outputTemplate: "----------------------{NewLine}" +
                        "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}" +
                        "----------------------{NewLine}",
                        path: GetUserLogPath(baseLogPath, userId.ToString()),
                        //formatter: new JsonFormatter(),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 30,
                        shared: true,
                        flushToDiskInterval: TimeSpan.FromSeconds(1)
                    )
                )
            )
            .WriteTo.Logger(lc => lc
                .Filter.ByExcluding(e => e.Properties.ContainsKey("UserId"))
                .MinimumLevel.Debug()
                .Enrich.FromLogContext()
                .WriteTo.File(
                    outputTemplate : "----------------------{NewLine}" +
                    "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}" +
                    "----------------------{NewLine}",
                    path: GetAnonymousLogPath(baseLogPath),
                    //formatter: new JsonFormatter(),
                    rollingInterval: RollingInterval.Infinite,
                    retainedFileCountLimit: 30,
                    shared: true,
                    flushToDiskInterval: TimeSpan.FromSeconds(1)
                )
            );
    }

    private static string GetUserLogPath(string basePath, string userId)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var fileName = $"{userId}-{timestamp}.txt";
        return Path.Combine(basePath, "users", fileName);
    }

    private static string GetAnonymousLogPath(string basePath)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var fileName = $"anonymous-{timestamp}.txt";
        return Path.Combine(basePath, "anonymous", fileName);
    }
}
