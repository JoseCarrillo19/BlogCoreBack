using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.DTOs.Creacion.Comentarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComentariosController(IComentarioService comentarioService) : ControllerBase
    {
        private readonly IComentarioService _comentarioService = comentarioService;

        [HttpGet("publicacion/{publicacionId}")]
        public async Task<IActionResult> GetByPublicacion(int publicacionId)
        {
            var comentarios = await _comentarioService.GetComentariosPorPublicacion(publicacionId);
            return Ok(comentarios);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearComentarioDto dto)
        {
            var nuevo = await _comentarioService.CrearComentario(dto);
            return Ok(nuevo);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id, [FromBody] EditarComentarioDto dto)
        {
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var resultado = await _comentarioService.EditarComentario(id, usuarioId, dto.Contenido);
            if (!resultado)
                return Forbid();

            return Ok(new { message = "Comentario actualizado" });
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var resultado = await _comentarioService.EliminarComentario(id, usuarioId);
            if (!resultado)
                return Forbid();

            return Ok(new { message = "Comentario eliminado" });
        }
    }
}
