using BlogCoreBack.Application.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.User;

[ApiController]
[Route("api/usuarios")]
public class UsuarioFotoController(IPerfilService perfilService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("{id}/foto-perfil")]
    public async Task<IActionResult> ObtenerFotoPerfil(int id)
    {
        var foto = await perfilService.ObtenerFotoPerfilAsync(id);
        if (foto is null)
            return NotFound();

        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        Response.Headers.Pragma = "no-cache";

        return File(foto.Value.Data, foto.Value.ContentType);
    }
}
