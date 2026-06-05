using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RankingController(
    IRankingService rankingService,
    ICurrentUserService currentUser) : ControllerBase
{
    [Authorize(Policy = PolicyNames.AuthenticatedUser)]
    [HttpGet]
    public async Task<IActionResult> ObtenerRanking()
    {
        var usuarioId = currentUser.GetRequiredUserId();
        var ranking = await rankingService.ObtenerRankingAsync(usuarioId);
        return Ok(ranking);
    }
}
