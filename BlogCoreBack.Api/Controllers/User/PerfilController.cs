using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.User;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.AuthenticatedUser)]
public class PerfilController(
    IPerfilService perfilService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet("foto-perfil/estado")]
    public async Task<IActionResult> GetEstadoFoto()
    {
        var id = currentUser.GetRequiredUserId();
        var tiene = await perfilService.TieneFotoPerfilAsync(id);
        var version = await perfilService.ObtenerVersionFotoPerfilAsync(id);
        return Ok(new { tieneFotoPerfil = tiene, fotoPerfilVersion = version });
    }

    [HttpPost("foto-perfil")]
    [RequestSizeLimit(2 * 1024 * 1024)]
    public async Task<IActionResult> SubirFotoPerfil(IFormFile archivo)
    {
        if (archivo is null || archivo.Length == 0)
            return BadRequest(new { message = "Debe enviar una imagen." });

        var id = currentUser.GetRequiredUserId();
        await perfilService.ActualizarFotoPerfilAsync(
            id,
            archivo.OpenReadStream(),
            archivo.ContentType,
            archivo.Length);

        var version = await perfilService.ObtenerVersionFotoPerfilAsync(id);
        return Ok(new { message = "Foto de perfil actualizada.", tieneFotoPerfil = true, fotoPerfilVersion = version });
    }

    [HttpDelete("foto-perfil")]
    public async Task<IActionResult> EliminarFotoPerfil()
    {
        await perfilService.EliminarFotoPerfilAsync(currentUser.GetRequiredUserId());
        return Ok(new { message = "Foto de perfil eliminada.", tieneFotoPerfil = false, fotoPerfilVersion = 0L });
    }
}
