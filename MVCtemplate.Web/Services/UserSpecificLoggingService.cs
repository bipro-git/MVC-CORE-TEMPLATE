using Serilog.Context;
using System.Security.Claims;

namespace MVCtemplate.Web.Services;

public interface IUserSpecificLoggingService
{
    void SetUserContext(string userId);
    void ClearUserContext();
    string GetCurrentUserId();
}

public class UserSpecificLoggingService : IUserSpecificLoggingService
{
    private string? _currentUserId;
    private readonly string _anonymousUserId = "anonymous";

    public UserSpecificLoggingService()
    {
    }

    public void SetUserContext(string userId)
    {
        _currentUserId = userId;
        LogContext.PushProperty("UserId", userId);
    }

    public void ClearUserContext()
    {
        _currentUserId = null;
        LogContext.PushProperty("UserId", _anonymousUserId);
    }

    public string GetCurrentUserId()
    {
        return _currentUserId ?? _anonymousUserId;
    }
}
