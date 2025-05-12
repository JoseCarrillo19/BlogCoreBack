using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;
using BlogCoreBack.Domain.Entities.Curso;

namespace BlogCoreBack.Application.Interfaces
{
    public interface ICursoService
    {
        Task<int> CrearCursoAsync(CursoCreateDto dto);
        Task EditarCursoAsync(CursoEditDto dto);
        Task<CursoFormDto?> ObtenerCursoParaEdicionAsync(int id);
        Task<Curso?> ObtenerCursoCompletoAsync(int id);
    }

}
