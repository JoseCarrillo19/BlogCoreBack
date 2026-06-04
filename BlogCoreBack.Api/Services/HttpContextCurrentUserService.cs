using System.Security.Claims;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Common.Exceptions;

namespace BlogCoreBack.Api.Services;

public sealed class HttpContextCurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public int? UserId
    {
        get
        {
            var value = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : null;
        }
    }

    public string? Email => User?.FindFirstValue(ClaimTypes.Email);

    public string? Role => User?.FindFirstValue(ClaimTypes.Role);

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public int GetRequiredUserId() =>
        UserId ?? throw new UnauthorizedException("Sesión no válida o expirada.");
}
