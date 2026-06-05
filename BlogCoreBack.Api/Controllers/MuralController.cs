using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.DTOs.Mural;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.AuthenticatedUser)]
public class MuralController(
    IMuralService muralService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPublicaciones()
    {
        var items = await muralService.GetPublicacionesAprobadasAsync();
        return Ok(items);
    }

    [HttpGet("en-revision/cantidad")]
    public async Task<IActionResult> GetCantidadEnRevision()
    {
        var cantidad = await muralService.GetCantidadEnRevisionAsync(currentUser.GetRequiredUserId());
        return Ok(new { cantidad });
    }

    [HttpPost]
    public async Task<IActionResult> CrearPublicacion([FromBody] CrearMuralPublicacionDto dto)
    {
        var resultado = await muralService.CrearPublicacionAsync(dto, currentUser.GetRequiredUserId());
        return Ok(resultado);
    }

    [HttpGet("{publicacionId}/comentarios")]
    public async Task<IActionResult> GetComentarios(int publicacionId)
    {
        var items = await muralService.GetComentariosAsync(publicacionId);
        return Ok(items);
    }

    [HttpPost("{publicacionId}/comentarios")]
    public async Task<IActionResult> CrearComentario(
        int publicacionId, [FromBody] CrearMuralComentarioDto dto)
    {
        var nuevo = await muralService.CrearComentarioAsync(
            publicacionId, dto, currentUser.GetRequiredUserId());
        return Ok(nuevo);
    }

    [HttpDelete("comentarios/{comentarioId}")]
    public async Task<IActionResult> EliminarComentario(int comentarioId)
    {
        await muralService.EliminarComentarioAsync(comentarioId, currentUser.GetRequiredUserId());
        return Ok(new { message = "Comentario eliminado" });
    }
}
