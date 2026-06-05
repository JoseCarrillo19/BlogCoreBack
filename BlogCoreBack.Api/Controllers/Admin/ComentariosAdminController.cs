using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Interfaces.Creacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/comentarios")]
[Authorize(Policy = PolicyNames.ContentManagement)]
public class ComentariosAdminController(
    IComentarioService comentarioService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet("pendientes")]
    public async Task<IActionResult> GetPendientes()
    {
        var items = await comentarioService.GetComentariosPendientesAsync();
        return Ok(items);
    }

    [HttpPost("{id}/aprobar")]
    public async Task<IActionResult> Aprobar(int id)
    {
        await comentarioService.AprobarComentarioAsync(id, currentUser.GetRequiredUserId());
        return Ok(new { message = "Comentario aprobado" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await comentarioService.EliminarComentarioAdminAsync(id);
        return Ok(new { message = "Comentario eliminado" });
    }
}
