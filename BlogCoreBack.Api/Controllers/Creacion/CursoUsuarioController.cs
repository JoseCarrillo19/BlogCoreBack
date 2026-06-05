using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Creacion
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursoUsuarioController(
        ICursoUsuarioService cursoUsuarioService,
        ICurrentUserService currentUser) : ControllerBase
    {
        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPost("inscribirse")]
        public async Task<IActionResult> Inscribirse([FromBody] CursoInscripcionDto dto)
        {
            var usuarioId = currentUser.GetRequiredUserId();
            await cursoUsuarioService.InscribirseAsync(dto.CursoId, usuarioId);
            return Ok(new { message = "Inscripción exitosa" });
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("disponibles")]
        public async Task<IActionResult> ObtenerCursosDisponibles()
        {
            var cursos = await cursoUsuarioService.ObtenerCursosDisponiblesAsync(currentUser.GetRequiredUserId());
            return Ok(cursos);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("mis-cursos")]
        public async Task<IActionResult> MisCursos([FromQuery] bool soloCompletados = false)
        {
            var cursos = await cursoUsuarioService.ObtenerCursosInscritosAsync(
                currentUser.GetRequiredUserId(), soloCompletados);
            return Ok(cursos);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPost("marcar-leccion")]
        public async Task<IActionResult> MarcarLeccion([FromBody] CursoProgresoLeccionDto dto)
        {
            await cursoUsuarioService.MarcarLeccionComoVistaAsync(dto, currentUser.GetRequiredUserId());
            return Ok(new { message = "Lección marcada como vista" });
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpPost("finalizar")]
        public async Task<IActionResult> FinalizarCurso([FromBody] CursoFinalizacionDto dto)
        {
            var result = await cursoUsuarioService.FinalizarCursoAsync(
                dto, currentUser.GetRequiredUserId());
            return Ok(result);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("logros-perfil")]
        public async Task<IActionResult> ObtenerLogrosPerfil()
        {
            var logros = await cursoUsuarioService.ObtenerLogrosPerfilAsync(
                currentUser.GetRequiredUserId());
            return Ok(logros);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("cursos-completados")]
        public async Task<IActionResult> ObtenerCursosCompletados(
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanoPagina = 8)
        {
            var result = await cursoUsuarioService.ObtenerCursosCompletadosPaginadosAsync(
                currentUser.GetRequiredUserId(), pagina, tamanoPagina);
            return Ok(result);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("certificado")]
        public async Task<IActionResult> DescargarCertificado([FromQuery] int cursoId)
        {
            var pdf = await cursoUsuarioService.GenerarCertificadoPdfAsync(
                cursoId, currentUser.GetRequiredUserId());
            return File(pdf, "application/pdf", $"certificado-curso-{cursoId}.pdf");
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("progreso")]
        public async Task<IActionResult> ObtenerProgreso([FromQuery] int cursoId)
        {
            var usuarioId = currentUser.GetRequiredUserId();
            var progreso = await cursoUsuarioService.ObtenerProgresoDetalladoAsync(cursoId, usuarioId);
            if (progreso is null)
                return NotFound(new { message = "No está inscrito en este curso." });

            return Ok(progreso);
        }

        [Authorize(Policy = PolicyNames.AuthenticatedUser)]
        [HttpGet("detalle")]
        public async Task<IActionResult> ObtenerCursoDetalle([FromQuery] int cursoId)
        {
            var usuarioId = currentUser.GetRequiredUserId();
            var curso = await cursoUsuarioService.ObtenerCursoParaUsuarioAsync(cursoId, usuarioId);
            if (curso is null)
                return NotFound(new { message = "Curso no encontrado o no está inscrito." });

            return Ok(curso);
        }
    }
}
