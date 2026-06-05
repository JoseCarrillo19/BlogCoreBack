using System.Collections.Generic;
using System.Threading.Tasks;
using BlogCoreBack.Application.DTOs.Creacion.Comentarios;

namespace BlogCoreBack.Application.Interfaces.Creacion;

public interface IComentarioService
{
    Task<IEnumerable<ComentarioDto>> GetComentariosPorPublicacion(int publicacionId);
    Task<ComentarioDto> CrearComentario(CrearComentarioDto dto, int usuarioId);
    Task EditarComentario(int comentarioId, int usuarioId, string nuevoContenido);
    Task EliminarComentario(int comentarioId, int usuarioId);
    Task<IEnumerable<ComentarioModeracionDto>> GetComentariosPendientesAsync();
    Task AprobarComentarioAsync(int comentarioId, int adminId);
    Task EliminarComentarioAdminAsync(int comentarioId);
}
