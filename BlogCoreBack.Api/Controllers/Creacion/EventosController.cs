using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventosController : ControllerBase
    {
        private readonly IEventoService _eventoService;

        public EventosController(IEventoService eventoService)
        {
            _eventoService = eventoService;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventoResponseDto>>> GetAll()
        {
            var eventos = await _eventoService.GetAllAsync();
            return Ok(eventos);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<EventoResponseDto>> GetById(int id)
        {
            var evento = await _eventoService.GetByIdAsync(id);
            if (evento == null) return NotFound();

            return Ok(evento);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<int>> Create([FromBody] EventoCreateDto dto)
        {
            var id = await _eventoService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] EventoEditDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var updated = await _eventoService.UpdateAsync(dto);
            return updated ? NoContent() : NotFound();
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _eventoService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
