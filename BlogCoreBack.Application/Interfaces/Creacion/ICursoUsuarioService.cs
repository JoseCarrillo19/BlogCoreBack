using System.Collections.Generic;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

namespace BlogCoreBack.Application.Interfaces.Creacion;

public interface ICursoUsuarioService
{
	Task InscribirseAsync(CursoInscripcionDto dto);

	Task<IEnumerable<CursoInscritoDto>> ObtenerCursosInscritosAsync(int usuarioId, bool soloCompletados);

	Task MarcarLeccionComoVistaAsync(CursoProgresoLeccionDto dto);

	Task FinalizarCursoAsync(CursoFinalizacionDto dto);

	Task<int> ObtenerPorcentajeProgresoAsync(int cursoId, int usuarioId);

	Task<List<CursoDisponibleDto>> ObtenerCursosDisponiblesAsync(int usuarioId);

	Task<CursoUsuarioDetalleDto?> ObtenerCursoParaUsuarioAsync(int cursoId, int usuarioId);
}
