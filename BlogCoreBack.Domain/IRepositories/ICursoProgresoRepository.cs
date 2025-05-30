using BlogCoreBack.Domain.Entities.Curso;

namespace BlogCoreBack.Domain.IRepositories
{
    public interface ICursoProgresoRepository
    {
        Task<bool> ExisteInscripcionAsync(int cursoId, int usuarioId);
        Task InscribirAsync(CursoProgresoUsuario inscripcion);
        Task<CursoProgresoUsuario?> ObtenerProgresoAsync(int cursoId, int usuarioId);
        Task<IEnumerable<Curso>> ObtenerCursosAsync(int usuarioId, bool soloCompletados);
        Task<int> ObtenerTotalLeccionesAsync(int cursoId);
        Task<int> ObtenerLeccionesCompletadasAsync(int cursoId, int usuarioId);
        Task<List<Curso>> GetCursosDisponiblesParaUsuarioAsync(int usuarioId);
        Task<Curso?> ObtenerCursoCompletoParaUsuarioAsync(int cursoId, int usuarioId);
        void Update(CursoProgresoUsuario progreso);
        Task SaveAsync();
    }

}
