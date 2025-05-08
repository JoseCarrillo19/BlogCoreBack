using BlogCoreBack.Application.DTOs;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    public class LoginController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request) =>
             Ok(await _authService.LoginAsync(request));
    }
}
