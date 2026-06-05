using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/mural")]
[Authorize(Policy = PolicyNames.SuperAdminOnly)]
public class MuralAdminController(
    IMuralService muralService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet("pendientes")]
    public async Task<IActionResult> GetPendientes()
    {
        var items = await muralService.GetPendientesAsync();
        return Ok(items);
    }

    [HttpPost("{id}/aprobar")]
    public async Task<IActionResult> Aprobar(int id)
    {
        await muralService.AprobarPublicacionAsync(id, currentUser.GetRequiredUserId());
        return Ok(new { message = "Publicación aprobada y visible en el mural" });
    }

    [HttpPost("{id}/rechazar")]
    public async Task<IActionResult> Rechazar(int id)
    {
        await muralService.RechazarPublicacionAsync(id, currentUser.GetRequiredUserId());
        return Ok(new { message = "Publicación rechazada" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await muralService.EliminarPublicacionAdminAsync(id);
        return Ok(new { message = "Publicación eliminada" });
    }
}
