using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.DTOs.Creacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventosController(
        IEventoService eventoService,
        ICurrentUserService currentUser) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventoResponseDto>>> GetAll()
        {
            int? usuarioId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                try { usuarioId = currentUser.GetRequiredUserId(); } catch { /* público */ }
            }
            var eventos = await eventoService.GetAllParaUsuarioAsync(usuarioId);
            return Ok(eventos);
        }

        [HttpGet("por-fecha")]
        public async Task<ActionResult<IEnumerable<EventoResponseDto>>> GetByFecha([FromQuery] DateTime fecha)
        {
            var eventos = await eventoService.GetByFechaAsync(fecha);
            return Ok(eventos);
        }

        [HttpGet("{id}/asistentes")]
        public async Task<IActionResult> GetAsistentes(int id)
        {
            var evento = await eventoService.GetByIdAsync(id);
            if (evento is null)
                return NotFound();

            var asistentes = await eventoService.ObtenerAsistentesAsync(id);
            return Ok(asistentes);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPost("{id}/asistir")]
        public async Task<IActionResult> Asistir(int id)
        {
            var ok = await eventoService.RegistrarAsistenciaAsync(id, currentUser.GetRequiredUserId());
            if (!ok)
                return BadRequest(new { message = "No hay cupo disponible o el evento no existe." });
            return Ok(new { message = "Te has registrado al evento." });
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpDelete("{id}/asistir")]
        public async Task<IActionResult> CancelarAsistencia(int id)
        {
            await eventoService.CancelarAsistenciaAsync(id, currentUser.GetRequiredUserId());
            return Ok(new { message = "Asistencia cancelada." });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EventoResponseDto>> GetById(int id)
        {
            var evento = await eventoService.GetByIdAsync(id);
            if (evento == null) return NotFound();

            return Ok(evento);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<int>> Create([FromForm] EventoCreateDto dto)
        {
            var id = await eventoService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> Update(int id, [FromForm] EventoEditDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var updated = await eventoService.UpdateAsync(dto);
            return updated ? NoContent() : NotFound();
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await eventoService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }

    }
}
