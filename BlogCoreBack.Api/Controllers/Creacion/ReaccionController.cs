using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion;

[ApiController]
[Route("api/[controller]")]
public class ReaccionController(IReaccionService reaccionService) : ControllerBase
{
    private readonly IReaccionService _reaccionService = reaccionService;

    [Authorize(Policy = PolicyNames.AuthenticatedUser)]
    [HttpPost("dar")]
    public async Task<IActionResult> DarReaccion([FromQuery] int publicacionId, [FromQuery] string tipo = "like")
    {
        var usuarioId = User.GetUserId();
        var resultado = await _reaccionService.DarReaccionAsync(usuarioId, publicacionId, tipo);

        if (!resultado)
            return BadRequest("Ya has reaccionado a esta publicación.");

        return Ok("Reacción registrada.");
    }

    [Authorize(Policy = PolicyNames.AuthenticatedUser)]
    [HttpDelete("quitar")]
    public async Task<IActionResult> QuitarReaccion([FromQuery] int publicacionId)
    {
        var usuarioId = User.GetUserId();
        var resultado = await _reaccionService.QuitarReaccionAsync(usuarioId, publicacionId);

        if (!resultado)
            return NotFound("No existe una reacción para eliminar.");

        return Ok("Reacción eliminada.");
    }

    [AllowAnonymous]
    [HttpGet("total")]
    public async Task<IActionResult> ObtenerTotal([FromQuery] int publicacionId)
    {
        var total = await _reaccionService.ObtenerTotalReaccionesAsync(publicacionId);
        return Ok(total);
    }

    [Authorize(Policy = PolicyNames.AuthenticatedUser)]
    [HttpGet("ya-reacciono")]
    public async Task<IActionResult> YaReacciono([FromQuery] int publicacionId)
    {
        var usuarioId = User.GetUserId();
        var yaReacciono = await _reaccionService.YaReaccionoAsync(usuarioId, publicacionId);
        return Ok(new { Reacciono = yaReacciono });
    }
}
