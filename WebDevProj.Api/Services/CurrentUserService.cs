using System.Security.Claims;

namespace WebDevProj.Api.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int GetUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User
            .FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Пользователь не аутентифицирован.");
        }

        return userId;
    }

    public bool IsAdmin()
    {
        return _httpContextAccessor.HttpContext?.User
            .IsInRole("Admin") ?? false;
    }
}
