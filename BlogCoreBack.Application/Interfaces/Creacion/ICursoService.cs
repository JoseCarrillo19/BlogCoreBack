using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;

namespace BlogCoreBack.Application.Interfaces.Creacion;

public interface ICursoService
{
	Task<int> CrearCursoAsync(CursoCreateDto dto);
	Task EditarCursoAsync(CursoEditDto dto);
	Task<CursoFormDto?> ObtenerCursoParaEdicionAsync(int id);
	Task<CursoFormDto?> ObtenerCursoCompletoAsync(int id);
	Task<IEnumerable<CursoListadoDto>> GetAllForAdminAsync();
	Task<bool> EliminarCursoAsync(int id);
	Task<CursoInscritosResumenDto?> ObtenerInscritosAsync(int cursoId);
}
