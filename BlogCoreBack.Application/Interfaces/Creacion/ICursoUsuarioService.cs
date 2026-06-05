using System.Collections.Generic;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

namespace BlogCoreBack.Application.Interfaces.Creacion;

public interface ICursoUsuarioService
{
    Task InscribirseAsync(int cursoId, int usuarioId);
    Task<IEnumerable<CursoInscritoDto>> ObtenerCursosInscritosAsync(int usuarioId, bool soloCompletados);
    Task MarcarLeccionComoVistaAsync(CursoProgresoLeccionDto dto, int usuarioId);
    Task<CursoFinalizacionResultDto> FinalizarCursoAsync(CursoFinalizacionDto dto, int usuarioId);
    Task<int> ObtenerPorcentajeProgresoAsync(int cursoId, int usuarioId);
    Task<CursoProgresoEstadoDto?> ObtenerProgresoDetalladoAsync(int cursoId, int usuarioId);
    Task<List<CursoDisponibleDto>> ObtenerCursosDisponiblesAsync(int usuarioId);
    Task<CursoUsuarioDetalleDto?> ObtenerCursoParaUsuarioAsync(int cursoId, int usuarioId);
    Task<PerfilLogrosDto> ObtenerLogrosPerfilAsync(int usuarioId);
    Task<CursosCompletadosPaginadosDto> ObtenerCursosCompletadosPaginadosAsync(
        int usuarioId, int pagina, int tamanoPagina);
    Task<byte[]> GenerarCertificadoPdfAsync(int cursoId, int usuarioId);
}
