using BlogCoreBack.Application.DTOs.Parametrizacion.Categoria;
using BlogCoreBack.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Parametrizacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController(ICategoriaService service) : ControllerBase
    {
        private readonly ICategoriaService _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.ObtenerTodasAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var categoria = await _service.ObtenerPorIdAsync(id);
            return categoria == null ? NotFound() : Ok(categoria);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoriaCreateDto dto)
        {
            await _service.CrearAsync(dto);
            return Ok(new { mensaje = "Categoría creada correctamente" });
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] CategoriaUpdateDto dto)
        {
            await _service.ActualizarAsync(dto);
            return Ok(new { mensaje = "Categoría actualizada correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.EliminarAsync(id);
            return Ok(new { mensaje = "Categoría eliminada correctamente" });
        }
    }
}
