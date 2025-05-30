using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.Interfaces;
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

        /// <summary>
        /// Inscribe al usuario en un curso.
        /// </summary>
        [Authorize]
        [HttpPost("inscribirse")]
        public async Task<IActionResult> Inscribirse([FromBody] CursoInscripcionDto dto)
        {
            await _cursoUsuarioService.InscribirseAsync(dto);
            return Ok(new { message = "Inscripción exitosa" });
        }

        [HttpGet("disponibles")]
        public async Task<IActionResult> ObtenerCursosDisponibles([FromQuery] int usuarioId)
        {
            var cursos = await _cursoUsuarioService.ObtenerCursosDisponiblesAsync(usuarioId);
            return Ok(cursos);
        }


        /// <summary>
        /// Obtiene los cursos del usuario (en progreso o finalizados).
        /// </summary>
        [Authorize]
        [HttpGet("mis-cursos")]
        public async Task<IActionResult> MisCursos([FromQuery] int usuarioId, [FromQuery] bool soloCompletados = false)
        {
            var cursos = await _cursoUsuarioService.ObtenerCursosInscritosAsync(usuarioId, soloCompletados);
            return Ok(cursos);
        }

        /// <summary>
        /// Marca una lección como vista y actualiza el progreso.
        /// </summary>
        [Authorize]
        [HttpPost("marcar-leccion")]
        public async Task<IActionResult> MarcarLeccion([FromBody] CursoProgresoLeccionDto dto)
        {
            await _cursoUsuarioService.MarcarLeccionComoVistaAsync(dto);
            return Ok(new { message = "Lección marcada como vista" });
        }

        /// <summary>
        /// Finaliza un curso con calificación opcional.
        /// </summary>
        [Authorize]
        [HttpPost("finalizar")]
        public async Task<IActionResult> FinalizarCurso([FromBody] CursoFinalizacionDto dto)
        {
            await _cursoUsuarioService.FinalizarCursoAsync(dto);
            return Ok(new { message = "Curso finalizado correctamente" });
        }

        /// <summary>
        /// Obtiene el porcentaje actual de progreso en un curso.
        /// </summary>
        [Authorize]
        [HttpGet("progreso")]
        public async Task<IActionResult> ObtenerProgreso([FromQuery] int cursoId, [FromQuery] int usuarioId)
        {
            var porcentaje = await _cursoUsuarioService.ObtenerPorcentajeProgresoAsync(cursoId, usuarioId);
            return Ok(new { cursoId, usuarioId, porcentaje });
        }

        [Authorize]
        [HttpGet("detalle")]
        public async Task<IActionResult> ObtenerCursoDetalle([FromQuery] int cursoId, [FromQuery] int usuarioId)
        {
            var curso = await _cursoUsuarioService.ObtenerCursoParaUsuarioAsync(cursoId, usuarioId);
            return Ok(curso);
        }

    }
}
