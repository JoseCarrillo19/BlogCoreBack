using BlogCoreBack.Application.DTOs.Parametrizacion.Versiculo;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Parametrizacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class VersiculoController(IVersiculoService service) : ControllerBase
    {
        private readonly IVersiculoService _service = service;

        /// <summary>
        /// Obtener todos los versículos registrados
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var resultado = await _service.ObtenerTodosAsync();
            return Ok(resultado);
        }

        /// <summary>
        /// Registrar un nuevo versículo
        /// </summary>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearVersiculoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _service.CrearAsync(dto);
            return Ok(new { mensaje = "Versículo creado correctamente" });
        }

        /// <summary>
        /// Editar un versículo existente
        /// </summary>
        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] EditarVersiculoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _service.EditarAsync(dto);
            return Ok(new { mensaje = "Versículo actualizado correctamente" });
        }

        /// <summary>
        /// Eliminar un versículo por ID
        /// </summary>
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _service.EliminarAsync(id);
            return Ok(new { mensaje = "Versículo eliminado correctamente" });
        }

        /// <summary>
        /// Activar o desactivar un versículo
        /// </summary>
        [Authorize]
        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] bool activo)
        {
            await _service.CambiarEstadoAsync(id, activo);
            return Ok(new { mensaje = $"Versículo {(activo ? "activado" : "desactivado")} correctamente" });
        }
    }
}
