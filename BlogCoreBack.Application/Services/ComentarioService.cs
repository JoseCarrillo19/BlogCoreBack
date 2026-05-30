using BlogCoreBack.Application.DTOs.Creacion.Comentarios;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.IRepositories;

namespace BlogCoreBack.Application.Services
{
    public class ComentarioService(IComentarioRepository comentarioRepo) : IComentarioService
    {
        private readonly IComentarioRepository _comentarioRepo = comentarioRepo;

        public async Task<IEnumerable<ComentarioDto>> GetComentariosPorPublicacion(int publicacionId)
        {
            var comentarios = await _comentarioRepo.GetByPublicacionIdAsync(publicacionId);

            return comentarios.Select(c => new ComentarioDto
            {
                Id = c.Id,
                Contenido = c.Contenido,
                Autor = $"{c.Usuario?.FirstName} {c.Usuario?.LastName}",
                UsuarioId = c.UsuarioId,
                FechaCreacion = c.FechaCreacion
            });
        }

        public async Task<ComentarioDto> CrearComentario(CrearComentarioDto dto)
        {
            var comentario = new Comentario
            {
                PublicacionId = dto.PublicacionId,
                UsuarioId = dto.UsuarioId,
                Contenido = dto.Contenido
            };

            var nuevo = await _comentarioRepo.AddAsync(comentario);

            return new ComentarioDto
            {
                Id = nuevo.Id,
                Contenido = nuevo.Contenido,
                Autor = $"{nuevo.Usuario?.FirstName} {nuevo.Usuario?.LastName}",
                FechaCreacion = nuevo.FechaCreacion
            };
        }

        public async Task<bool> EditarComentario(int comentarioId, int usuarioId, string nuevoContenido)
        {
            var comentario = await _comentarioRepo.GetByIdAsync(comentarioId);
            if (comentario == null || comentario.UsuarioId != usuarioId)
                return false;

            comentario.Contenido = nuevoContenido;
            comentario.FechaModificacion = DateTime.UtcNow;
            await _comentarioRepo.UpdateAsync(comentario);
            return true;
        }

        public async Task<bool> EliminarComentario(int comentarioId, int usuarioId)
        {
            var comentario = await _comentarioRepo.GetByIdAsync(comentarioId);
            if (comentario == null || comentario.UsuarioId != usuarioId)
                return false;

            await _comentarioRepo.DeleteAsync(comentario);
            return true;
        }
    }
}
