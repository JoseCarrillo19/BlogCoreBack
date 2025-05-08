using BlogCoreBack.Application.DTOs;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    public class CheckController(ITokenService authService) : ControllerBase
    {
        private readonly ITokenService _authService = authService;

        [HttpPost("check-session")]
        public async Task<IActionResult> CheckSession([FromBody] CheckSessionRequest request)
        {
            try
            {
                var ok = await _authService.CheckSessionAsync(request.AccessToken!);
                return Ok(new { valid = ok });
            }
            catch
            {
                return Unauthorized(new { valid = false, message = "Sesión inválida o expirada" });
            }
        }
    }
}
