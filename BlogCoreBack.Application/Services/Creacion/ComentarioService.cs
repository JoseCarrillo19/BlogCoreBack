using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.DTOs.Creacion.Comentarios;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Application.Interfaces.Creacion;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

namespace BlogCoreBack.Application.Services.Creacion;

public class ComentarioService(
    IComentarioRepository comentarioRepo,
    IPlatformRepository platformRepository,
    IAuditoriaService auditoriaService) : IComentarioService
{
    public async Task<IEnumerable<ComentarioDto>> GetComentariosPorPublicacion(int publicacionId)
    {
        return (await comentarioRepo.GetByPublicacionIdAsync(publicacionId))
            .Select(c => new ComentarioDto
            {
                Id = c.Id,
                Contenido = c.Contenido,
                Autor = $"{c.AutorFirstName} {c.AutorLastName}".Trim(),
                UsuarioId = c.UsuarioId,
                FechaCreacion = c.FechaCreacion,
                TieneFotoPerfil = c.TieneFotoPerfil
            });
    }

    public async Task<ComentarioDto> CrearComentario(CrearComentarioDto dto, int usuarioId)
    {
        var comentario = new Comentario
        {
            PublicacionId = dto.PublicacionId,
            UsuarioId = usuarioId,
            Contenido = dto.Contenido,
            Aprobado = true,
            FechaAprobacion = DateTime.UtcNow
        };

        var nuevo = await comentarioRepo.AddAsync(comentario);
        return new ComentarioDto
        {
            Id = nuevo.Id,
            Contenido = nuevo.Contenido,
            Autor = $"{nuevo.Usuario?.FirstName} {nuevo.Usuario?.LastName}".Trim(),
            UsuarioId = usuarioId,
            FechaCreacion = nuevo.FechaCreacion,
            TieneFotoPerfil = nuevo.Usuario?.FotoPerfil is { Length: > 0 }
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

    public async Task<IEnumerable<ComentarioModeracionDto>> GetComentariosPendientesAsync()
    {
        var items = await platformRepository.GetComentariosPendientesAsync();
        return items.Select(c => new ComentarioModeracionDto
        {
            Id = c.Id,
            Contenido = c.Contenido,
            Autor = $"{c.Usuario?.FirstName} {c.Usuario?.LastName}".Trim(),
            PublicacionId = c.PublicacionId,
            PublicacionTitulo = c.Publicacion?.TituloCorto ?? "Publicación",
            FechaCreacion = c.FechaCreacion
        });
    }

    public async Task AprobarComentarioAsync(int comentarioId, int adminId)
    {
        await platformRepository.AprobarComentarioAsync(comentarioId, adminId);
        await auditoriaService.RegistrarAsync(
            "Comentario", comentarioId, "Aprobar", adminId, $"admin-{adminId}");
    }

    public async Task EliminarComentarioAdminAsync(int comentarioId)
    {
        await platformRepository.AdminEliminarComentarioAsync(comentarioId);
        await auditoriaService.RegistrarAsync(
            "Comentario", comentarioId, "EliminarAdmin", null, "admin");
    }
}
