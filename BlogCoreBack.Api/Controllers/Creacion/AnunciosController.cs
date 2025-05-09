using BlogCoreBack.Application.DTOs.Creacion;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnunciosController : ControllerBase
    {
        private readonly IAnuncioService _anuncioService;

        public AnunciosController(IAnuncioService anuncioService)
        {
            _anuncioService = anuncioService;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AnuncioResponseDto>>> GetAll()
        {
            var anuncios = await _anuncioService.GetAllAsync();
            return Ok(anuncios);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<AnuncioResponseDto>> GetById(int id)
        {
            var anuncio = await _anuncioService.GetByIdAsync(id);
            if (anuncio == null) return NotFound();

            return Ok(anuncio);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<int>> Create([FromBody] AnuncioCreateDto dto)
        {
            var id = await _anuncioService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] AnuncioEditDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var updated = await _anuncioService.UpdateAsync(dto);
            return updated ? NoContent() : NotFound();
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _anuncioService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
