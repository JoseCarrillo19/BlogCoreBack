using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories;

public class MuralRepository(ApplicationDbContext context) : IMuralRepository
{
    public async Task<IEnumerable<MuralPublicacion>> GetAprobadasAsync()
    {
        return await context.MuralPublicaciones
            .AsNoTracking()
            .Where(p => p.Aprobado && !p.Rechazado)
            .OrderByDescending(p => p.FechaCreacion)
            .Select(p => new MuralPublicacion
            {
                Id = p.Id,
                Contenido = p.Contenido,
                FechaCreacion = p.FechaCreacion,
                UsuarioId = p.UsuarioId,
                Aprobado = p.Aprobado,
                Rechazado = p.Rechazado,
                Usuario = new Usuario
                {
                    Id = p.Usuario.Id,
                    FirstName = p.Usuario.FirstName,
                    LastName = p.Usuario.LastName,
                    FotoPerfil = p.Usuario.FotoPerfil != null && p.Usuario.FotoPerfil.Length > 0
                        ? new byte[1] : null
                }
            })
            .ToListAsync();
    }

    public async Task<MuralPublicacion?> GetPublicacionByIdAsync(int id)
    {
        return await context.MuralPublicaciones
            .Include(p => p.Usuario)
            .FirstOrDefaultAsync(p => p.Id == id && p.Aprobado && !p.Rechazado);
    }

    public async Task<MuralPublicacion> AddPublicacionAsync(MuralPublicacion publicacion)
    {
        context.MuralPublicaciones.Add(publicacion);
        await context.SaveChangesAsync();
        await context.Entry(publicacion).Reference(p => p.Usuario).LoadAsync();
        return publicacion;
    }

    public async Task<IEnumerable<MuralPublicacion>> GetPendientesAsync()
    {
        return await context.MuralPublicaciones
            .Include(p => p.Usuario)
            .Where(p => !p.Aprobado && !p.Rechazado)
            .OrderByDescending(p => p.FechaCreacion)
            .ToListAsync();
    }

    public async Task<IEnumerable<MuralPublicacion>> GetEnRevisionPorUsuarioAsync(int usuarioId)
    {
        return await context.MuralPublicaciones
            .AsNoTracking()
            .Where(p => p.UsuarioId == usuarioId && !p.Aprobado && !p.Rechazado)
            .OrderByDescending(p => p.FechaCreacion)
            .ToListAsync();
    }

    public async Task AprobarPublicacionAsync(int id, int adminId)
    {
        var item = await context.MuralPublicaciones.FindAsync(id)
            ?? throw new InvalidOperationException("Publicación no encontrada");
        item.Aprobado = true;
        item.Rechazado = false;
        item.FechaAprobacion = DateTime.UtcNow;
        item.AprobadoPorUsuarioId = adminId;
        await context.SaveChangesAsync();
    }

    public async Task RechazarPublicacionAsync(int id, int adminId)
    {
        var item = await context.MuralPublicaciones.FindAsync(id)
            ?? throw new InvalidOperationException("Publicación no encontrada");
        item.Aprobado = false;
        item.Rechazado = true;
        item.FechaAprobacion = DateTime.UtcNow;
        item.AprobadoPorUsuarioId = adminId;
        await context.SaveChangesAsync();
    }

    public async Task EliminarPublicacionAsync(int id)
    {
        var item = await context.MuralPublicaciones
            .Include(p => p.Comentarios)
            .FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new InvalidOperationException("Publicación no encontrada");
        context.MuralComentarios.RemoveRange(item.Comentarios);
        context.MuralPublicaciones.Remove(item);
        await context.SaveChangesAsync();
    }

    public async Task<IEnumerable<MuralComentario>> GetComentariosAsync(int muralPublicacionId)
    {
        return await context.MuralComentarios
            .Where(c => c.MuralPublicacionId == muralPublicacionId)
            .OrderByDescending(c => c.FechaCreacion)
            .Select(c => new MuralComentario
            {
                Id = c.Id,
                Contenido = c.Contenido,
                FechaCreacion = c.FechaCreacion,
                FechaModificacion = c.FechaModificacion,
                MuralPublicacionId = c.MuralPublicacionId,
                UsuarioId = c.UsuarioId,
                Usuario = new Usuario
                {
                    Id = c.Usuario.Id,
                    FirstName = c.Usuario.FirstName,
                    LastName = c.Usuario.LastName,
                    FotoPerfil = c.Usuario.FotoPerfil != null && c.Usuario.FotoPerfil.Length > 0
                        ? new byte[1] : null
                }
            })
            .ToListAsync();
    }

    public async Task<MuralComentario?> GetComentarioByIdAsync(int id)
    {
        return await context.MuralComentarios
            .Include(c => c.Usuario)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<MuralComentario> AddComentarioAsync(MuralComentario comentario)
    {
        context.MuralComentarios.Add(comentario);
        await context.SaveChangesAsync();
        await context.Entry(comentario).Reference(c => c.Usuario).LoadAsync();
        return comentario;
    }

    public async Task DeleteComentarioAsync(MuralComentario comentario)
    {
        context.MuralComentarios.Remove(comentario);
        await context.SaveChangesAsync();
    }
}
