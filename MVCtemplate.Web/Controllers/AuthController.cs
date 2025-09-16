using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MVCtemplate.Web.Services;
using Serilog;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace MVCtemplate.Web.Controllers;

public class AuthController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly IUserSpecificLoggingService _userLoggingService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IConfiguration configuration, 
        IUserSpecificLoggingService userLoggingService,
        ILogger<AuthController> logger)
    {
        _configuration = configuration;
        _userLoggingService = userLoggingService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        // Simple authentication for demo purposes
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            _logger.LogWarning("Login attempt with empty credentials");
            ModelState.AddModelError("", "Username and password are required");
            return View();
        }

        // For demo purposes, accept any username/password
        // In real application, validate against database
        var userId = $"user_{username}_{DateTime.Now:yyyyMMddHHmmss}";
        
        _logger.LogInformation("User {Username} attempting login", username);

        // Create JWT token
        var token = GenerateJwtToken(userId, username);

        // Set user context for logging
        _userLoggingService.SetUserContext(userId);

        _logger.LogInformation("User {Username} with ID {UserId} successfully logged in", username, userId);

        // Set authentication cookie
        Response.Cookies.Append("jwt_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddHours(1)
        });

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [Authorize]
    public IActionResult Logout()
    {
        var userId = _userLoggingService.GetCurrentUserId();
        _logger.LogInformation("User {UserId} logging out", userId);

        // Clear user context
        _userLoggingService.ClearUserContext();

        // Clear authentication cookie
        Response.Cookies.Delete("jwt_token");

        _logger.LogInformation("User {UserId} successfully logged out", userId);

        return RedirectToAction("Index", "Home");
    }

    private string GenerateJwtToken(string userId, string username)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, username),
            new Claim("user_id", userId)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
