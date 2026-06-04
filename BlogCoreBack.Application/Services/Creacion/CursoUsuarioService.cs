using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;
using BlogCoreBack.Application.Interfaces.Creacion;
using BlogCoreBack.Domain.Entities.Curso;
using BlogCoreBack.Domain.Repositories;

namespace BlogCoreBack.Application.Services.Creacion;

public class CursoUsuarioService(ICursoProgresoRepository cursoProgresoRepository) : ICursoUsuarioService
{
    public async Task InscribirseAsync(int cursoId, int usuarioId)
    {
        if (await cursoProgresoRepository.ExisteInscripcionAsync(cursoId, usuarioId))
            return;

        await cursoProgresoRepository.InscribirAsync(new CursoProgresoUsuario
        {
            CursoId = cursoId,
            UsuarioId = usuarioId,
            PorcentajeCompletado = 0,
            Estado = "En Progreso",
            FechaInicio = DateTime.UtcNow
        });
        await cursoProgresoRepository.SaveAsync();
    }

    public async Task<List<CursoDisponibleDto>> ObtenerCursosDisponiblesAsync(int usuarioId)
    {
        return (await cursoProgresoRepository.GetCursosDisponiblesParaUsuarioAsync(usuarioId))
            .Select(c => new CursoDisponibleDto
            {
                Id = c.Id,
                Titulo = c.Titulo,
                DescripcionCorta = c.DescripcionCorta,
                ImagenBase64 = c.ImagenDestacada is { Length: > 0 }
                    ? $"data:image/png;base64,{Convert.ToBase64String(c.ImagenDestacada)}"
                    : null
            }).ToList();
    }

    public async Task<IEnumerable<CursoInscritoDto>> ObtenerCursosInscritosAsync(int usuarioId, bool soloCompletados)
    {
        return (await cursoProgresoRepository.ObtenerCursosAsync(usuarioId, soloCompletados))
            .Select(x =>
            {
                var progreso = x.CursoProgresoUsuarios.FirstOrDefault(p => p.UsuarioId == usuarioId);
                return new CursoInscritoDto
                {
                    Id = x.Id,
                    Titulo = x.Titulo,
                    DescripcionCorta = x.DescripcionCorta,
                    ImagenBase64 = x.ImagenDestacada is { Length: > 0 }
                        ? $"data:image/jpeg;base64,{Convert.ToBase64String(x.ImagenDestacada)}"
                        : null,
                    PorcentajeCompletado = progreso?.PorcentajeCompletado ?? 0,
                    Estado = progreso?.Estado ?? "Desconocido"
                };
            });
    }

    public async Task MarcarLeccionComoVistaAsync(CursoProgresoLeccionDto dto, int usuarioId)
    {
        var progreso = await cursoProgresoRepository.ObtenerProgresoAsync(dto.CursoId, usuarioId)
            ?? throw new BusinessRuleException("No está inscrito en este curso.");

        progreso.LeccionActualId = dto.LeccionId;
        var totalLecciones = await cursoProgresoRepository.ObtenerTotalLeccionesAsync(dto.CursoId);
        var completadas = await cursoProgresoRepository.ObtenerLeccionesCompletadasAsync(dto.CursoId, usuarioId);
        progreso.PorcentajeCompletado = totalLecciones == 0
            ? 0
            : (int)Math.Round(completadas * 100.0 / totalLecciones);

        cursoProgresoRepository.Update(progreso);
        await cursoProgresoRepository.SaveAsync();
    }

    public async Task FinalizarCursoAsync(CursoFinalizacionDto dto, int usuarioId)
    {
        var progreso = await cursoProgresoRepository.ObtenerProgresoAsync(dto.CursoId, usuarioId)
            ?? throw new BusinessRuleException("No está inscrito en este curso.");

        progreso.Estado = "Completado";
        progreso.FechaFinalizacion = DateTime.UtcNow;
        progreso.CalificacionFinal = dto.CalificacionFinal.GetValueOrDefault();
        progreso.PorcentajeCompletado = 100;

        cursoProgresoRepository.Update(progreso);
        await cursoProgresoRepository.SaveAsync();
    }

    public async Task<int> ObtenerPorcentajeProgresoAsync(int cursoId, int usuarioId) =>
        (await cursoProgresoRepository.ObtenerProgresoAsync(cursoId, usuarioId))?.PorcentajeCompletado ?? 0;

    public async Task<CursoUsuarioDetalleDto?> ObtenerCursoParaUsuarioAsync(int cursoId, int usuarioId)
    {
        var curso = await cursoProgresoRepository.ObtenerCursoCompletoParaUsuarioAsync(cursoId, usuarioId);
        if (curso is null)
            return null;

        return new CursoUsuarioDetalleDto
        {
            Id = curso.Id,
            Titulo = curso.Titulo,
            DescripcionLarga = curso.DescripcionLarga,
            VideoIntroUrl = curso.VideoIntroUrl,
            ImagenBase64 = curso.ImagenDestacada is { Length: > 0 }
                ? $"data:image/png;base64,{Convert.ToBase64String(curso.ImagenDestacada)}"
                : null,
            Modulos = curso.Modulos
                .OrderBy(m => m.Orden)
                .Select(m => new ModuloUsuarioDto
                {
                    Titulo = m.Titulo,
                    Descripcion = m.Descripcion,
                    Lecciones = m.Lecciones
                        .OrderBy(l => l.Orden)
                        .Select(l => new LeccionUsuarioDto
                        {
                            Id = l.Id,
                            Titulo = l.Titulo,
                            ContenidoHtml = l.ContenidoHtml,
                            VideoUrl = l.VideoUrl,
                            DocumentoAdjuntoBase64 = l.DocumentoAdjunto is { Length: > 0 }
                                ? $"data:application/pdf;base64,{Convert.ToBase64String(l.DocumentoAdjunto)}"
                                : null,
                            Preguntas = l.Preguntas
                                .OrderBy(p => p.Orden)
                                .Select(p => new PreguntaUsuarioDto
                                {
                                    TextoPregunta = p.TextoPregunta,
                                    Tipo = p.Tipo,
                                    Opciones = p.Opciones.Select(o => new OpcionPreguntaUsuarioDto
                                    {
                                        TextoOpcion = o.TextoOpcion,
                                        EsCorrecta = o.EsCorrecta
                                    }).ToList()
                                }).ToList()
                        }).ToList()
                }).ToList()
        };
    }
}
