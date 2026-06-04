using BlogCoreBack.Application.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BlogCoreBack.Api.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    public class RegistrarController(IRegistroService registroService) : ControllerBase
    {
        [EnableRateLimiting("auth")]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO request)
        {
            await registroService.RegistrarAsync(request);
            return Ok(new { status = true, message = "Usuario registrado exitosamente" });
        }
    }
}
