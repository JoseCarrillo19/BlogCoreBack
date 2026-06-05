using BlogCoreBack.Application.DTOs.Mural;

namespace BlogCoreBack.Application.Interfaces;

public interface IMuralService
{
    Task<IEnumerable<MuralPublicacionDto>> GetPublicacionesAprobadasAsync();
    Task<CrearMuralPublicacionResponseDto> CrearPublicacionAsync(CrearMuralPublicacionDto dto, int usuarioId);
    Task<int> GetCantidadEnRevisionAsync(int usuarioId);
    Task<IEnumerable<MuralComentarioDto>> GetComentariosAsync(int muralPublicacionId);
    Task<MuralComentarioDto> CrearComentarioAsync(int muralPublicacionId, CrearMuralComentarioDto dto, int usuarioId);
    Task EliminarComentarioAsync(int comentarioId, int usuarioId);

    Task<IEnumerable<MuralPublicacionModeracionDto>> GetPendientesAsync();
    Task AprobarPublicacionAsync(int id, int adminId);
    Task RechazarPublicacionAsync(int id, int adminId);
    Task EliminarPublicacionAdminAsync(int id);
}
