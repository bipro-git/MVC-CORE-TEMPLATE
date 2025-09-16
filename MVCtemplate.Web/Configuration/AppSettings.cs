namespace MVCtemplate.Web.Configuration;

public class AppSettings
{
    public ConnectionStrings ConnectionStrings { get; set; } = new();
    public JwtSettings Jwt { get; set; } = new();
    public SerilogSettings Serilog { get; set; } = new();
    public CacheSettings Cache { get; set; } = new();
    public RateLimitSettings RateLimit { get; set; } = new();
    public SecuritySettings Security { get; set; } = new();
}

public class ConnectionStrings
{
    public string DefaultConnection { get; set; } = string.Empty;
    public string RedisConnection { get; set; } = string.Empty;
}

public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
}

public class SerilogSettings
{
    public string MinimumLevel { get; set; } = "Information";
    public string SeqUrl { get; set; } = string.Empty;
    public string LogPath { get; set; } = "logs/log.txt";
}

public class CacheSettings
{
    public bool UseRedis { get; set; } = false;
    public int DefaultExpirationMinutes { get; set; } = 30;
    public string RedisConnectionString { get; set; } = string.Empty;
}

public class RateLimitSettings
{
    public int PermitLimit { get; set; } = 100;
    public int WindowInMinutes { get; set; } = 1;
    public int QueueLimit { get; set; } = 10;
}

public class SecuritySettings
{
    public bool RequireHttps { get; set; } = true;
    public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
    public bool EnableCors { get; set; } = true;
}
