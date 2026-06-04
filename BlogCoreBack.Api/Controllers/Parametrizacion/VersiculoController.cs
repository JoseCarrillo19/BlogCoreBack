using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.DTOs.Parametrizacion.Versiculo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Parametrizacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class VersiculoController(IVersiculoService service) : ControllerBase
    {
        private readonly IVersiculoService _service = service;

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var resultado = await _service.ObtenerTodosAsync();
            return Ok(resultado);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearVersiculoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _service.CrearAsync(dto);
            return Ok(new { mensaje = "Versículo creado correctamente" });
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] EditarVersiculoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _service.EditarAsync(dto);
            return Ok(new { mensaje = "Versículo actualizado correctamente" });
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _service.EliminarAsync(id);
            return Ok(new { mensaje = "Versículo eliminado correctamente" });
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] bool activo)
        {
            await _service.CambiarEstadoAsync(id, activo);
            return Ok(new { mensaje = $"Versículo {(activo ? "activado" : "desactivado")} correctamente" });
        }
    }
}
