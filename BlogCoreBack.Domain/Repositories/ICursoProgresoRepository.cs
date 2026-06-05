using BlogCoreBack.Domain.Entities.Curso;

namespace BlogCoreBack.Domain.Repositories
{
    public interface ICursoProgresoRepository
    {
        Task<bool> ExisteInscripcionAsync(int cursoId, int usuarioId);
        Task InscribirAsync(CursoProgresoUsuario inscripcion);
        Task<CursoProgresoUsuario?> ObtenerProgresoAsync(int cursoId, int usuarioId);
        Task<IEnumerable<Curso>> ObtenerCursosAsync(int usuarioId, bool soloCompletados);
        Task<int> ObtenerTotalLeccionesAsync(int cursoId);
        Task<int> ContarLeccionesCompletadasAsync(int cursoId, int usuarioId);
        Task<List<int>> ObtenerIdsLeccionesCompletadasAsync(int cursoId, int usuarioId);
        Task RegistrarLeccionCompletadaAsync(int usuarioId, int cursoId, int leccionId);
        Task<int?> ObtenerModuloIdPorLeccionAsync(int leccionId);
        Task<List<Curso>> GetCursosDisponiblesParaUsuarioAsync(int usuarioId);
        Task<Curso?> ObtenerCursoCompletoParaUsuarioAsync(int cursoId, int usuarioId);
        Task<int> ObtenerTotalPreguntasAsync(int cursoId);
        Task<bool> ExisteInsigniaAsync(int usuarioId, int cursoId, string tipo);
        Task RegistrarInsigniaAsync(UsuarioInsigniaCurso insignia);
        Task<List<UsuarioInsigniaCurso>> ObtenerInsigniasUsuarioAsync(int usuarioId);
        Task<List<CursoProgresoUsuario>> ObtenerCursosCompletadosAsync(int usuarioId);
        Task<Curso?> ObtenerCursoResumenAsync(int cursoId);
        void Update(CursoProgresoUsuario progreso);
        Task SaveAsync();
    }

}
