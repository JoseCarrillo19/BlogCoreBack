using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Domain.Entities.Curso;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly ICursoService _cursoService;

        public CursosController(ICursoService cursoService)
        {
            _cursoService = cursoService;
        }

        /// <summary>
        /// Crea un nuevo curso completo con módulos, lecciones y preguntas.
        /// </summary>
        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CrearCurso([FromForm] CursoCreateDto dto)
        {
            var id = await _cursoService.CrearCursoAsync(dto);
            return CreatedAtAction(nameof(ObtenerCurso), new { id }, new { id });
        }

        /// <summary>
        /// Edita un curso existente.
        /// </summary>
        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> EditarCurso(int id, [FromForm] CursoEditDto dto)
        {
            if (id != dto.Id)
                return BadRequest("El ID no coincide");

            await _cursoService.EditarCursoAsync(dto);
            return NoContent();
        }

        /// <summary>
        /// Obtiene el detalle completo de un curso.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Curso>> ObtenerCurso(int id)
        {
            var curso = await _cursoService.ObtenerCursoCompletoAsync(id);
            if (curso == null)
                return NotFound();

            return Ok(curso);
        }
    }
}
