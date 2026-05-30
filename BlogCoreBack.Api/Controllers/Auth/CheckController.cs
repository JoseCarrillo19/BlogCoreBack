using BlogCoreBack.Application.DTOs.Auth;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogCoreBack.Api.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    public class CheckController(ITokenService authService) : ControllerBase
    {
        private readonly ITokenService _authService = authService;

       // [Authorize]
        [HttpPost("check-session")]
        public async Task<IActionResult> CheckSession([FromBody] CheckSessionRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim is null)
                return Unauthorized(new { valid = false, message = "No se pudo extraer el ID del token" });

            var userId = int.Parse(userIdClaim.Value);
            var ok = await _authService.CheckSessionAsync(userId);

            if (!ok)
                return Unauthorized(new { valid = false, message = "Sesión inválida o expirada" });

            return Ok(new { valid = true });
        }
    }
}
