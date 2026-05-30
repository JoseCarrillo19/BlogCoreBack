using BlogCoreBack.Application.DTOs.Creacion.Comentarios;

namespace BlogCoreBack.Application.Interfaces
{
    public interface IComentarioService
    {
        Task<IEnumerable<ComentarioDto>> GetComentariosPorPublicacion(int publicacionId);
        Task<ComentarioDto> CrearComentario(CrearComentarioDto dto);
        Task<bool> EditarComentario(int comentarioId, int usuarioId, string nuevoContenido);
        Task<bool> EliminarComentario(int comentarioId, int usuarioId);
    }
}
