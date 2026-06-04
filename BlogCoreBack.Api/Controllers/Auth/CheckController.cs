using BlogCoreBack.Api.Extensions;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    public class CheckController(ITokenService authService) : ControllerBase
    {
        private readonly ITokenService _authService = authService;

        [Authorize]
        [HttpPost("check-session")]
        public async Task<IActionResult> CheckSession()
        {
            var userId = User.GetUserId();
            var ok = await _authService.CheckSessionAsync(userId);

            if (!ok)
                return Unauthorized(new { valid = false, message = "Sesión inválida o expirada" });

            return Ok(new { valid = true });
        }
    }
}
