using BlogCoreBack.Domain.Entities.Curso;

namespace BlogCoreBack.Domain.Repositories
{
    public interface ICursoRepository : IGenericRepository<Curso>
    {
        Task<Curso?> GetCursoCompletoByIdAsync(int id);
        Task<List<Curso>> GetAllForAdminAsync();
        Task<int> ContarInscripcionesAsync(int cursoId);
        Task<List<CursoProgresoUsuario>> ListarInscritosPorCursoAsync(int cursoId);
        Task<bool> EliminarCursoAsync(int id);
        void RemoveModulosDelCurso(Curso curso);
    }

}
