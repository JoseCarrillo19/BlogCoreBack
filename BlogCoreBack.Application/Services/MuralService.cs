using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.DTOs.Mural;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;

namespace BlogCoreBack.Application.Services;

public class MuralService(
    IMuralRepository muralRepository,
    IAuditoriaService auditoriaService) : IMuralService
{
    private const string MensajeRevision =
        "Tu publicación está siendo revisada. Apenas sea aprobada será visible en el mural.";

    public async Task<IEnumerable<MuralPublicacionDto>> GetPublicacionesAprobadasAsync()
    {
        var items = await muralRepository.GetAprobadasAsync();
        var result = new List<MuralPublicacionDto>();

        foreach (var item in items)
        {
            var comentarios = await muralRepository.GetComentariosAsync(item.Id);
            result.Add(MapPublicacion(item, comentarios.Count()));
        }

        return result;
    }

    public async Task<CrearMuralPublicacionResponseDto> CrearPublicacionAsync(
        CrearMuralPublicacionDto dto, int usuarioId)
    {
        var publicacion = new MuralPublicacion
        {
            Contenido = dto.Contenido.Trim(),
            UsuarioId = usuarioId,
            Aprobado = false,
            Rechazado = false
        };

        var creada = await muralRepository.AddPublicacionAsync(publicacion);

        return new CrearMuralPublicacionResponseDto
        {
            Id = creada.Id,
            EnRevision = true,
            Mensaje = MensajeRevision
        };
    }

    public async Task<int> GetCantidadEnRevisionAsync(int usuarioId)
    {
        var items = await muralRepository.GetEnRevisionPorUsuarioAsync(usuarioId);
        return items.Count();
    }

    public async Task<IEnumerable<MuralComentarioDto>> GetComentariosAsync(int muralPublicacionId)
    {
        var publicacion = await muralRepository.GetPublicacionByIdAsync(muralPublicacionId)
            ?? throw new NotFoundException("publicación del mural");

        var comentarios = await muralRepository.GetComentariosAsync(publicacion.Id);
        return comentarios.Select(MapComentario);
    }

    public async Task<MuralComentarioDto> CrearComentarioAsync(
        int muralPublicacionId, CrearMuralComentarioDto dto, int usuarioId)
    {
        var publicacion = await muralRepository.GetPublicacionByIdAsync(muralPublicacionId)
            ?? throw new NotFoundException("publicación del mural");

        var comentario = new MuralComentario
        {
            MuralPublicacionId = publicacion.Id,
            UsuarioId = usuarioId,
            Contenido = dto.Contenido.Trim()
        };

        var creado = await muralRepository.AddComentarioAsync(comentario);
        return MapComentario(creado);
    }

    public async Task EliminarComentarioAsync(int comentarioId, int usuarioId)
    {
        var comentario = await muralRepository.GetComentarioByIdAsync(comentarioId)
            ?? throw new NotFoundException("comentario");

        if (comentario.UsuarioId != usuarioId)
            throw new ForbiddenException();

        await muralRepository.DeleteComentarioAsync(comentario);
    }

    public async Task<IEnumerable<MuralPublicacionModeracionDto>> GetPendientesAsync()
    {
        var items = await muralRepository.GetPendientesAsync();
        return items.Select(p => new MuralPublicacionModeracionDto
        {
            Id = p.Id,
            Contenido = p.Contenido,
            Autor = $"{p.Usuario?.FirstName} {p.Usuario?.LastName}".Trim(),
            FechaCreacion = p.FechaCreacion
        });
    }

    public async Task AprobarPublicacionAsync(int id, int adminId)
    {
        await muralRepository.AprobarPublicacionAsync(id, adminId);
        await auditoriaService.RegistrarAsync(
            "MuralPublicacion", id, "Aprobar", adminId, $"admin-{adminId}");
    }

    public async Task RechazarPublicacionAsync(int id, int adminId)
    {
        await muralRepository.RechazarPublicacionAsync(id, adminId);
        await auditoriaService.RegistrarAsync(
            "MuralPublicacion", id, "Rechazar", adminId, $"admin-{adminId}");
    }

    public async Task EliminarPublicacionAdminAsync(int id)
    {
        await muralRepository.EliminarPublicacionAsync(id);
        await auditoriaService.RegistrarAsync(
            "MuralPublicacion", id, "EliminarAdmin", null, "superadmin");
    }

    private static MuralPublicacionDto MapPublicacion(MuralPublicacion item, int totalComentarios) =>
        new()
        {
            Id = item.Id,
            Contenido = item.Contenido,
            Autor = $"{item.Usuario?.FirstName} {item.Usuario?.LastName}".Trim(),
            UsuarioId = item.UsuarioId,
            FechaCreacion = item.FechaCreacion,
            TotalComentarios = totalComentarios,
            TieneFotoPerfil = item.Usuario?.FotoPerfil is { Length: > 0 }
        };

    private static MuralComentarioDto MapComentario(MuralComentario item) =>
        new()
        {
            Id = item.Id,
            Contenido = item.Contenido,
            Autor = $"{item.Usuario?.FirstName} {item.Usuario?.LastName}".Trim(),
            UsuarioId = item.UsuarioId,
            FechaCreacion = item.FechaCreacion,
            TieneFotoPerfil = item.Usuario?.FotoPerfil is { Length: > 0 }
        };
}
