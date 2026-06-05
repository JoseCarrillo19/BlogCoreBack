using BlogCoreBack.Domain.Entities;

namespace BlogCoreBack.Domain.Repositories;

public interface IMuralRepository
{
    Task<IEnumerable<MuralPublicacion>> GetAprobadasAsync();
    Task<MuralPublicacion?> GetPublicacionByIdAsync(int id);
    Task<MuralPublicacion> AddPublicacionAsync(MuralPublicacion publicacion);
    Task<IEnumerable<MuralPublicacion>> GetPendientesAsync();
    Task<IEnumerable<MuralPublicacion>> GetEnRevisionPorUsuarioAsync(int usuarioId);
    Task AprobarPublicacionAsync(int id, int adminId);
    Task RechazarPublicacionAsync(int id, int adminId);
    Task EliminarPublicacionAsync(int id);

    Task<IEnumerable<MuralComentario>> GetComentariosAsync(int muralPublicacionId);
    Task<MuralComentario?> GetComentarioByIdAsync(int id);
    Task<MuralComentario> AddComentarioAsync(MuralComentario comentario);
    Task DeleteComentarioAsync(MuralComentario comentario);
}
