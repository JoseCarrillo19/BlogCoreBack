using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.DTOs.Creacion.Comentarios;
using BlogCoreBack.Application.Interfaces.Creacion;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

namespace BlogCoreBack.Application.Services.Creacion;

public class ComentarioService(IComentarioRepository comentarioRepo) : IComentarioService
{
    public async Task<IEnumerable<ComentarioDto>> GetComentariosPorPublicacion(int publicacionId)
    {
        return (await comentarioRepo.GetByPublicacionIdAsync(publicacionId))
            .Select(c => new ComentarioDto
            {
                Id = c.Id,
                Contenido = c.Contenido,
                Autor = $"{c.Usuario?.FirstName} {c.Usuario?.LastName}".Trim(),
                UsuarioId = c.UsuarioId,
                FechaCreacion = c.FechaCreacion
            });
    }

    public async Task<ComentarioDto> CrearComentario(CrearComentarioDto dto, int usuarioId)
    {
        var comentario = new Comentario
        {
            PublicacionId = dto.PublicacionId,
            UsuarioId = usuarioId,
            Contenido = dto.Contenido
        };

        var nuevo = await comentarioRepo.AddAsync(comentario);
        return new ComentarioDto
        {
            Id = nuevo.Id,
            Contenido = nuevo.Contenido,
            Autor = nuevo.Usuario?.FirstName + " " + nuevo.Usuario?.LastName,
            UsuarioId = usuarioId,
            FechaCreacion = nuevo.FechaCreacion
        };
    }

    public async Task EditarComentario(int comentarioId, int usuarioId, string nuevoContenido)
    {
        var comentario = await comentarioRepo.GetByIdAsync(comentarioId)
            ?? throw new NotFoundException("comentario");

        if (comentario.UsuarioId != usuarioId)
            throw new ForbiddenException();

        comentario.Contenido = nuevoContenido;
        comentario.FechaModificacion = DateTime.UtcNow;
        await comentarioRepo.UpdateAsync(comentario);
    }

    public async Task EliminarComentario(int comentarioId, int usuarioId)
    {
        var comentario = await comentarioRepo.GetByIdAsync(comentarioId)
            ?? throw new NotFoundException("comentario");

        if (comentario.UsuarioId != usuarioId)
            throw new ForbiddenException();

        await comentarioRepo.DeleteAsync(comentario);
    }
}
