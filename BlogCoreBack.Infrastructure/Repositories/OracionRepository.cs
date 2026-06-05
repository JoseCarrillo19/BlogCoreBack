using BlogCoreBack.Domain.Constants;
using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories;

public class OracionRepository(ApplicationDbContext context) : IOracionRepository
{
    public async Task<IEnumerable<OracionPeticion>> GetPeticionesAsync(
        int usuarioId,
        string? filtroEstado,
        bool soloMias)
    {
        var query = context.OracionPeticiones.AsNoTracking().AsQueryable();

        if (soloMias)
        {
            query = query.Where(p => p.UsuarioId == usuarioId);
        }
        else
        {
            query = query.Where(p => p.EsPublica || p.UsuarioId == usuarioId);
        }

        if (!string.IsNullOrWhiteSpace(filtroEstado) &&
            OracionEstados.Todos.Contains(filtroEstado))
        {
            query = query.Where(p => p.Estado == filtroEstado);
        }

        return await query
            .OrderByDescending(p => p.FechaCreacion)
            .Select(p => new OracionPeticion
            {
                Id = p.Id,
                UsuarioId = p.UsuarioId,
                Titulo = p.Titulo,
                Contenido = p.Contenido,
                EsPublica = p.EsPublica,
                Estado = p.Estado,
                FechaCreacion = p.FechaCreacion,
                FechaActualizacion = p.FechaActualizacion,
                NotaRespuesta = p.NotaRespuesta,
                Usuario = new Usuario
                {
                    Id = p.Usuario!.Id,
                    FirstName = p.Usuario.FirstName,
                    LastName = p.Usuario.LastName,
                    FotoPerfil = p.Usuario.FotoPerfil != null && p.Usuario.FotoPerfil.Length > 0
                        ? new byte[1] : null
                }
            })
            .ToListAsync();
    }

    public async Task<OracionPeticion?> GetByIdAsync(int id)
    {
        return await context.OracionPeticiones
            .Include(p => p.Usuario)
            .Include(p => p.Intercesiones)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<OracionPeticion> AddAsync(OracionPeticion peticion)
    {
        context.OracionPeticiones.Add(peticion);
        await context.SaveChangesAsync();
        await context.Entry(peticion).Reference(p => p.Usuario).LoadAsync();
        return peticion;
    }

    public async Task UpdateAsync(OracionPeticion peticion)
    {
        context.OracionPeticiones.Update(peticion);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(OracionPeticion peticion)
    {
        context.OracionIntercesiones.RemoveRange(peticion.Intercesiones);
        context.OracionPeticiones.Remove(peticion);
        await context.SaveChangesAsync();
    }

    public async Task<bool> YaIntercedioAsync(int peticionId, int usuarioId)
    {
        return await context.OracionIntercesiones
            .AnyAsync(i => i.OracionPeticionId == peticionId && i.UsuarioId == usuarioId);
    }

    public async Task AddIntercesionAsync(OracionIntercesion intercesion)
    {
        context.OracionIntercesiones.Add(intercesion);
        await context.SaveChangesAsync();
    }

    public async Task<int> ContarIntercesionesAsync(int peticionId)
    {
        return await context.OracionIntercesiones
            .CountAsync(i => i.OracionPeticionId == peticionId);
    }
}
