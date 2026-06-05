using BlogCoreBack.Application.DTOs.Admin;
using BlogCoreBack.Application.Interfaces.Admin;
using BlogCoreBack.Domain.Repositories;

namespace BlogCoreBack.Application.Services.Admin;

public class DashboardService(IPlatformRepository platformRepository) : IDashboardService
{
    public async Task<DashboardDto> ObtenerResumenAsync()
    {
        var stats = await platformRepository.ObtenerEstadisticasDashboardAsync();
        var publicaciones = await platformRepository.ObtenerEstadisticasPublicacionesAsync(10);

        return new DashboardDto
        {
            UsuariosActivos = stats.UsuariosActivos,
            PublicacionesRecientes = stats.PublicacionesRecientes,
            CursosConInscripciones = stats.CursosConInscripciones,
            ComentariosPendientes = stats.ComentariosPendientes,
            EventosProximos = stats.EventosProximos,
            TopPublicaciones = publicaciones.Select(p => new PublicacionStatDto
            {
                PublicacionId = p.PublicacionId,
                Titulo = p.Titulo,
                TotalVistas = p.TotalVistas,
                TotalReacciones = p.TotalReacciones
            }).ToList()
        };
    }
}
