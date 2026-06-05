using BlogCoreBack.Application.DTOs.Ranking;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Constants;
using BlogCoreBack.Domain.Repositories;

namespace BlogCoreBack.Application.Services;

public class RankingService(ICursoProgresoRepository cursoProgresoRepository) : IRankingService
{
    public async Task<RankingResponseDto> ObtenerRankingAsync(int? usuarioActualId)
    {
        var datos = await cursoProgresoRepository.ObtenerDatosRankingAsync();

        var entradas = datos
            .Select(d =>
            {
                var puntosInsignias = d.TotalInsignias * CursoRules.PuntosPorInsignia;
                var puntosCursos = (int)Math.Round(d.SumaCalificacionesCursos);
                return new RankingEntryDto
                {
                    UsuarioId = d.UsuarioId,
                    NombreCompleto = $"{d.FirstName} {d.LastName}".Trim(),
                    Iniciales = ObtenerIniciales(d.FirstName, d.LastName),
                    CursosCompletados = d.CursosCompletados,
                    TotalInsignias = d.TotalInsignias,
                    PuntosInsignias = puntosInsignias,
                    PuntosCursos = puntosCursos,
                    PuntajeTotal = puntosInsignias + puntosCursos,
                    EsUsuarioActual = usuarioActualId == d.UsuarioId,
                    TieneFotoPerfil = d.TieneFotoPerfil
                };
            })
            .OrderByDescending(e => e.PuntajeTotal)
            .ThenByDescending(e => e.CursosCompletados)
            .ThenBy(e => e.NombreCompleto)
            .ToList();

        for (var i = 0; i < entradas.Count; i++)
            entradas[i].Posicion = i + 1;

        var miPosicion = usuarioActualId.HasValue
            ? entradas.FirstOrDefault(e => e.UsuarioId == usuarioActualId.Value)
            : null;

        return new RankingResponseDto
        {
            Entradas = entradas,
            MiPosicion = miPosicion
        };
    }

    private static string ObtenerIniciales(string first, string last) =>
        $"{(first.Length > 0 ? first[0] : '?')}{(last.Length > 0 ? last[0] : '?')}".ToUpperInvariant();
}
