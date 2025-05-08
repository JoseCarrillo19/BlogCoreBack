using BlogCoreBack.Application.DTOs.Auth;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    public class RefreshController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;

        [HttpPost("refresh-token")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request) =>
              Ok(await _authService.RefrescarTokenAsync(request.RefreshToken));
    }
}
