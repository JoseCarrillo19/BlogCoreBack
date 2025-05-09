using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicacionesController : ControllerBase
    {
        private readonly IPublicacionService _publicacionService;

        public PublicacionesController(IPublicacionService publicacionService)
        {
            _publicacionService = publicacionService;
        }

        // GET: api/publicaciones
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PublicacionResponseDto>>> GetAll()
        {
            var publicaciones = await _publicacionService.GetAllAsync();
            return Ok(publicaciones);
        }

        // GET: api/publicaciones/5
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<PublicacionResponseDto>> GetById(int id)
        {
            var publicacion = await _publicacionService.GetByIdAsync(id);
            if (publicacion == null)
                return NotFound();

            return Ok(publicacion);
        }

        // POST: api/publicaciones
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<int>> Create([FromBody] PublicacionCreateDto dto)
        {
            var id = await _publicacionService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        // PUT: api/publicaciones/5
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] PublicacionEditDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID del recurso no coincide con el payload.");

            var updated = await _publicacionService.UpdateAsync(dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/publicaciones/5
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _publicacionService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
