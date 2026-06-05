using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.Repositories;

public interface IPlatformRepository
{
    Task RegistrarAuditoriaAsync(RegistroAuditoria registro);
    Task<DashboardStatsData> ObtenerEstadisticasDashboardAsync();
    Task<List<PublicacionStatsData>> ObtenerEstadisticasPublicacionesAsync(int top = 20);
    Task<IEnumerable<Comentario>> GetComentariosPendientesAsync();
    Task AprobarComentarioAsync(int comentarioId, int adminId);
    Task AdminEliminarComentarioAsync(int comentarioId);
    Task<bool> RegistrarAsistenciaEventoAsync(int eventoId, int usuarioId);
    Task<bool> CancelarAsistenciaEventoAsync(int eventoId, int usuarioId);
    Task<int> ContarAsistentesEventoAsync(int eventoId);
    Task<bool> UsuarioAsisteEventoAsync(int eventoId, int usuarioId);
    Task<List<EventoAsistenteData>> ListarAsistentesEventoAsync(int eventoId);
    Task<List<Etiqueta>> GetEtiquetasAsync();
    Task<Etiqueta> CrearEtiquetaAsync(string nombre);
    Task AsignarEtiquetasPublicacionAsync(int publicacionId, IEnumerable<int> etiquetaIds);
    Task<List<string>> GetEtiquetasPorPublicacionAsync(int publicacionId);
    Task<List<int>> ResolverEtiquetaIdsPorNombresAsync(IEnumerable<string> nombres);
    Task<List<RegistroAuditoria>> GetAuditoriaRecienteAsync(int top = 50);
}

public class DashboardStatsData
{
    public int UsuariosActivos { get; set; }
    public int PublicacionesRecientes { get; set; }
    public int CursosConInscripciones { get; set; }
    public int ComentariosPendientes { get; set; }
    public int EventosProximos { get; set; }
}

public class PublicacionStatsData
{
    public int PublicacionId { get; set; }
    public string Titulo { get; set; } = default!;
    public int TotalVistas { get; set; }
    public int TotalReacciones { get; set; }
}

public class EventoAsistenteData
{
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = default!;
    public string Apellido { get; set; } = default!;
    public bool TieneFotoPerfil { get; set; }
}
