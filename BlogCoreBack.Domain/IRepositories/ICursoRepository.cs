using BlogCoreBack.Domain.Entities.Curso;

namespace BlogCoreBack.Domain.IRepositories
{
    public interface ICursoRepository : IGenericRepository<Curso>
    {
        Task<Curso?> GetCursoCompletoByIdAsync(int id);
        void RemoveModulosDelCurso(Curso curso);
    }

}
