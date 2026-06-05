using BlogCoreBack.Domain.Entities;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogCoreBack.Infrastructure.Repositories;

public class PlatformRepository(ApplicationDbContext context) : IPlatformRepository
{
    public async Task RegistrarAuditoriaAsync(RegistroAuditoria registro)
    {
        await context.RegistrosAuditoria.AddAsync(registro);
        await context.SaveChangesAsync();
    }

    public async Task<DashboardStatsData> ObtenerEstadisticasDashboardAsync()
    {
        var hace30Dias = DateTime.UtcNow.AddDays(-30);
        var usuariosActivos = await context.Usuarios.CountAsync();
        var publicacionesRecientes = await context.Publicaciones
            .CountAsync(p => p.FechaCreacion >= hace30Dias);
        var cursosConInscripciones = await context.CursoProgresoUsuarios
            .Select(p => p.CursoId)
            .Distinct()
            .CountAsync();
        var comentariosPendientes = await context.Comentarios.CountAsync(c => !c.Aprobado);
        var eventosProximos = await context.Eventos
            .CountAsync(e => e.FechaEvento >= DateTime.UtcNow);

        return new DashboardStatsData
        {
            UsuariosActivos = usuariosActivos,
            PublicacionesRecientes = publicacionesRecientes,
            CursosConInscripciones = cursosConInscripciones,
            ComentariosPendientes = comentariosPendientes,
            EventosProximos = eventosProximos
        };
    }

    public async Task<List<PublicacionStatsData>> ObtenerEstadisticasPublicacionesAsync(int top = 20)
    {
        return await context.Publicaciones
            .Select(p => new PublicacionStatsData
            {
                PublicacionId = p.Id,
                Titulo = p.TituloCorto,
                TotalVistas = context.VistaPublicaciones.Count(v => v.PublicacionId == p.Id),
                TotalReacciones = context.Reacciones.Count(r => r.PublicacionId == p.Id)
            })
            .OrderByDescending(x => x.TotalVistas + x.TotalReacciones)
            .Take(top)
            .ToListAsync();
    }

    public async Task<IEnumerable<Comentario>> GetComentariosPendientesAsync()
        => await context.Comentarios
            .Include(c => c.Usuario)
            .Include(c => c.Publicacion)
            .Where(c => !c.Aprobado)
            .OrderByDescending(c => c.FechaCreacion)
            .ToListAsync();

    public async Task AprobarComentarioAsync(int comentarioId, int adminId)
    {
        var c = await context.Comentarios.FindAsync(comentarioId);
        if (c is null) return;
        c.Aprobado = true;
        c.FechaAprobacion = DateTime.UtcNow;
        c.AprobadoPorUsuarioId = adminId;
        await context.SaveChangesAsync();
    }

    public async Task AdminEliminarComentarioAsync(int comentarioId)
    {
        var c = await context.Comentarios.FindAsync(comentarioId);
        if (c is null) return;
        context.Comentarios.Remove(c);
        await context.SaveChangesAsync();
    }

    public async Task<bool> RegistrarAsistenciaEventoAsync(int eventoId, int usuarioId)
    {
        var evento = await context.Eventos
            .Include(e => e.Asistencias)
            .FirstOrDefaultAsync(e => e.Id == eventoId);
        if (evento is null) return false;

        if (await context.EventoAsistencias.AnyAsync(a =>
            a.EventoId == eventoId && a.UsuarioId == usuarioId))
            return true;

        if (evento.CupoMaximo.HasValue &&
            evento.Asistencias.Count >= evento.CupoMaximo.Value)
            return false;

        await context.EventoAsistencias.AddAsync(new EventoAsistencia
        {
            EventoId = eventoId,
            UsuarioId = usuarioId,
            FechaRegistro = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelarAsistenciaEventoAsync(int eventoId, int usuarioId)
    {
        var a = await context.EventoAsistencias.FirstOrDefaultAsync(x =>
            x.EventoId == eventoId && x.UsuarioId == usuarioId);
        if (a is null) return false;
        context.EventoAsistencias.Remove(a);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<int> ContarAsistentesEventoAsync(int eventoId)
        => await context.EventoAsistencias.CountAsync(a => a.EventoId == eventoId);

    public async Task<bool> UsuarioAsisteEventoAsync(int eventoId, int usuarioId)
        => await context.EventoAsistencias.AnyAsync(a =>
            a.EventoId == eventoId && a.UsuarioId == usuarioId);

    public async Task<List<EventoAsistenteData>> ListarAsistentesEventoAsync(int eventoId)
    {
        var registros = await context.EventoAsistencias
            .AsNoTracking()
            .Include(a => a.Usuario)
            .Where(a => a.EventoId == eventoId)
            .OrderBy(a => a.FechaRegistro)
            .ToListAsync();

        return registros.Select(a => new EventoAsistenteData
        {
            UsuarioId = a.UsuarioId,
            Nombre = a.Usuario?.FirstName ?? string.Empty,
            Apellido = a.Usuario?.LastName ?? string.Empty,
            TieneFotoPerfil = a.Usuario?.FotoPerfil is { Length: > 0 }
        }).ToList();
    }

    public async Task<List<Etiqueta>> GetEtiquetasAsync()
        => await context.Etiquetas.OrderBy(e => e.Nombre).ToListAsync();

    public async Task<Etiqueta> CrearEtiquetaAsync(string nombre)
    {
        var existente = await context.Etiquetas.FirstOrDefaultAsync(e =>
            e.Nombre.ToLower() == nombre.ToLower());
        if (existente is not null) return existente;

        var etiqueta = new Etiqueta { Nombre = nombre.Trim() };
        await context.Etiquetas.AddAsync(etiqueta);
        await context.SaveChangesAsync();
        return etiqueta;
    }

    public async Task AsignarEtiquetasPublicacionAsync(int publicacionId, IEnumerable<int> etiquetaIds)
    {
        var actuales = await context.PublicacionEtiquetas
            .Where(pe => pe.PublicacionId == publicacionId)
            .ToListAsync();
        context.PublicacionEtiquetas.RemoveRange(actuales);

        foreach (var id in etiquetaIds.Distinct())
        {
            await context.PublicacionEtiquetas.AddAsync(new PublicacionEtiqueta
            {
                PublicacionId = publicacionId,
                EtiquetaId = id
            });
        }
        await context.SaveChangesAsync();
    }

    public async Task<List<string>> GetEtiquetasPorPublicacionAsync(int publicacionId)
        => await context.PublicacionEtiquetas
            .Where(pe => pe.PublicacionId == publicacionId)
            .Include(pe => pe.Etiqueta)
            .Select(pe => pe.Etiqueta!.Nombre)
            .ToListAsync();

    public async Task<List<int>> ResolverEtiquetaIdsPorNombresAsync(IEnumerable<string> nombres)
    {
        var ids = new List<int>();
        foreach (var nombre in nombres.Select(n => n.Trim()).Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var etiqueta = await CrearEtiquetaAsync(nombre);
            ids.Add(etiqueta.Id);
        }
        return ids;
    }

    public async Task<List<RegistroAuditoria>> GetAuditoriaRecienteAsync(int top = 50)
        => await context.RegistrosAuditoria
            .OrderByDescending(a => a.FechaUtc)
            .Take(top)
            .ToListAsync();
}
