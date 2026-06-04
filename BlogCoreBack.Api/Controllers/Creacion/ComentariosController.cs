using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.DTOs.Creacion.Comentarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComentariosController(
        IComentarioService comentarioService,
        ICurrentUserService currentUser) : ControllerBase
    {
        [HttpGet("publicacion/{publicacionId}")]
        public async Task<IActionResult> GetByPublicacion(int publicacionId)
        {
            var comentarios = await comentarioService.GetComentariosPorPublicacion(publicacionId);
            return Ok(comentarios);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearComentarioDto dto)
        {
            var usuarioId = currentUser.GetRequiredUserId();
            var nuevo = await comentarioService.CrearComentario(dto, usuarioId);
            return Ok(nuevo);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id, [FromBody] EditarComentarioDto dto)
        {
            await comentarioService.EditarComentario(id, currentUser.GetRequiredUserId(), dto.Contenido);
            return Ok(new { message = "Comentario actualizado" });
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await comentarioService.EliminarComentario(id, currentUser.GetRequiredUserId());
            return Ok(new { message = "Comentario eliminado" });
        }
    }
}
