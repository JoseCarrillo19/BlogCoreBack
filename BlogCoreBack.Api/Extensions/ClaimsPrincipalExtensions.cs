using System.Security.Claims;

namespace BlogCoreBack.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("No se pudo obtener el identificador del usuario.");

        return int.Parse(claim);
    }
}
