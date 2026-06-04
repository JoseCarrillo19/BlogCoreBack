using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursoUsuarioController : ControllerBase
    {
        private readonly ICursoUsuarioService _cursoUsuarioService;

        public CursoUsuarioController(ICursoUsuarioService cursoUsuarioService)
        {
            _cursoUsuarioService = cursoUsuarioService;
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPost("inscribirse")]
        public async Task<IActionResult> Inscribirse([FromBody] CursoInscripcionDto dto)
        {
            await _cursoUsuarioService.InscribirseAsync(dto);
            return Ok(new { message = "Inscripción exitosa" });
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("disponibles")]
        public async Task<IActionResult> ObtenerCursosDisponibles([FromQuery] int usuarioId)
        {
            var cursos = await _cursoUsuarioService.ObtenerCursosDisponiblesAsync(usuarioId);
            return Ok(cursos);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("mis-cursos")]
        public async Task<IActionResult> MisCursos([FromQuery] int usuarioId, [FromQuery] bool soloCompletados = false)
        {
            var cursos = await _cursoUsuarioService.ObtenerCursosInscritosAsync(usuarioId, soloCompletados);
            return Ok(cursos);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPost("marcar-leccion")]
        public async Task<IActionResult> MarcarLeccion([FromBody] CursoProgresoLeccionDto dto)
        {
            await _cursoUsuarioService.MarcarLeccionComoVistaAsync(dto);
            return Ok(new { message = "Lección marcada como vista" });
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPost("finalizar")]
        public async Task<IActionResult> FinalizarCurso([FromBody] CursoFinalizacionDto dto)
        {
            await _cursoUsuarioService.FinalizarCursoAsync(dto);
            return Ok(new { message = "Curso finalizado correctamente" });
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("progreso")]
        public async Task<IActionResult> ObtenerProgreso([FromQuery] int cursoId, [FromQuery] int usuarioId)
        {
            var porcentaje = await _cursoUsuarioService.ObtenerPorcentajeProgresoAsync(cursoId, usuarioId);
            return Ok(new { cursoId, usuarioId, porcentaje });
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("detalle")]
        public async Task<IActionResult> ObtenerCursoDetalle([FromQuery] int cursoId, [FromQuery] int usuarioId)
        {
            var curso = await _cursoUsuarioService.ObtenerCursoParaUsuarioAsync(cursoId, usuarioId);
            return Ok(curso);
        }
    }
}
