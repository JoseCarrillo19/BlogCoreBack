using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;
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

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CursoListadoDto>>> ListarCursos()
        {
            var cursos = await _cursoService.GetAllForAdminAsync();
            return Ok(cursos);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CrearCurso([FromForm] CursoCreateDto dto)
        {
            var id = await _cursoService.CrearCursoAsync(dto);
            return CreatedAtAction(nameof(ObtenerCurso), new { id }, new { id });
        }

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

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpGet("{id}/inscritos")]
        public async Task<ActionResult<CursoInscritosResumenDto>> ObtenerInscritos(int id)
        {
            var resumen = await _cursoService.ObtenerInscritosAsync(id);
            if (resumen == null)
                return NotFound();

            return Ok(resumen);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpGet("{id}")]
        public async Task<ActionResult<CursoFormDto>> ObtenerCurso(int id)
        {
            var curso = await _cursoService.ObtenerCursoCompletoAsync(id);
            if (curso == null)
                return NotFound();

            return Ok(curso);
        }

        [Authorize(Policy = PolicyNames.ContentManagement)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCurso(int id)
        {
            var eliminado = await _cursoService.EliminarCursoAsync(id);
            if (!eliminado)
                return NotFound();

            return NoContent();
        }
    }
}
