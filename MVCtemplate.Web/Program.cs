using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MVCtemplate.Application.Interfaces;
using MVCtemplate.Application.Mappings;
using MVCtemplate.Application.Services;
using MVCtemplate.Application.Validators;
using MVCtemplate.Infrastructure;
using MVCtemplate.Web.Configuration;
using MVCtemplate.Web.Middlewares;
using MVCtemplate.Web.Services;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configure strongly-typed settings
builder.Services.Configure<AppSettings>(builder.Configuration);
var appSettings = builder.Configuration.Get<AppSettings>() ?? new AppSettings();

// Configure Serilog with user-specific logging
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "MVCtemplate")
    .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
    //.WriteTo.Console(outputTemplate:
    //    "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj} " +
    //    "(TraceId={TraceId}, CorrelationId={CorrelationId}){NewLine}{Exception}")
    .ConfigureUserSpecificLogging("logs")
    //.WriteTo.Seq(appSettings.Serilog.SeqUrl, restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Debug)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// Infrastructure + Application
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddScoped<ErrorHandlingMiddleware>();

// User-specific logging
builder.Services.AddSingleton<IUserSpecificLoggingService, UserSpecificLoggingService>();

// Caching
if (appSettings.Cache.UseRedis && !string.IsNullOrEmpty(appSettings.Cache.RedisConnectionString))
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = appSettings.Cache.RedisConnectionString;
    });
}
else
{
    builder.Services.AddMemoryCache();
}

// Rate Limiting - after: Add when package is stable
// builder.Services.AddRateLimiter(options => { ... })

// Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database")
    .AddCheck<MemoryHealthCheck>("memory")
    .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

// API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MVC Template API",
        Version = "v1",
        Description = "A comprehensive ASP.NET Core MVC template with best practices",
        Contact = new OpenApiContact
        {
            Name = "Your Name",
            Email = "your.email@example.com"
        }
    });

    // JWT Authentication in Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Include XML comments
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// CORS
if (appSettings.Security.EnableCors)
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("DefaultPolicy", policy =>
        {
            if (appSettings.Security.AllowedOrigins.Length > 0)
            {
                policy.WithOrigins(appSettings.Security.AllowedOrigins);
            }
            else
            {
                policy.AllowAnyOrigin();
            }
            policy.AllowAnyHeader();
            policy.AllowAnyMethod();
        });
    });
}

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = appSettings.Jwt.Issuer,
            ValidAudience = appSettings.Jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(appSettings.Jwt.Key))
        };
    });

builder.Services.AddAuthorization();

// MVC
builder.Services.AddControllersWithViews();

// Register all validators from Application assembly
builder.Services.AddValidatorsFromAssemblyContaining<UserValidator>();

// FluentValidation
builder.Services.AddFluentValidationAutoValidation(options =>
{
    options.DisableDataAnnotationsValidation = true;
});

// Response Compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

// Response Caching
builder.Services.AddResponseCaching();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MVC Template API v1");
        options.RoutePrefix = "swagger";
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Security Headers
app.UseMiddleware<SecurityHeadersMiddleware>();

// Correlation ID
app.UseMiddleware<CorrelationIdMiddleware>();

// Custom Middleware
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<UserLoggingMiddleware>();

// HTTPS Redirection
if (appSettings.Security.RequireHttps)
{
    app.UseHttpsRedirection();
}

// Response Compression
app.UseResponseCompression();

// Static Files
app.UseStaticFiles();

// Response Caching
app.UseResponseCaching();

// CORS
if (appSettings.Security.EnableCors)
{
    app.UseCors("DefaultPolicy");
}

// Routing
app.UseRouting();

// Rate Limiting - after: Add when package is stable
// app.UseRateLimiter()

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Health Checks
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var response = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description,
                duration = entry.Value.Duration.TotalMilliseconds
            }),
            totalDuration = report.TotalDuration.TotalMilliseconds
        };
        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }
});

// API Routes
app.MapControllers();

// MVC Routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Fallback route for SPA
app.MapFallbackToFile("index.html");

await app.RunAsync();

// Make Program class accessible for testing
public partial class Program { }