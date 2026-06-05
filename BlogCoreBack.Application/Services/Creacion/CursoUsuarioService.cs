using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogCoreBack.Application.Common.Exceptions;
using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;
using BlogCoreBack.Application.Interfaces.Creacion;
using BlogCoreBack.Domain.Constants;
using BlogCoreBack.Domain.Entities.Curso;
using BlogCoreBack.Domain.Repositories;
using BlogCoreBack.Application.Common.Pdf;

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
                    : null,
                FechaCreacion = c.FechaCreacion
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
                    Estado = progreso?.Estado ?? "Desconocido",
                    CalificacionFinal = progreso?.CalificacionFinal
                };
            });
    }

    public async Task MarcarLeccionComoVistaAsync(CursoProgresoLeccionDto dto, int usuarioId)
    {
        var progreso = await cursoProgresoRepository.ObtenerProgresoAsync(dto.CursoId, usuarioId)
            ?? throw new BusinessRuleException("No está inscrito en este curso.");

        await cursoProgresoRepository.RegistrarLeccionCompletadaAsync(
            usuarioId, dto.CursoId, dto.LeccionId);

        progreso.LeccionActualId = dto.LeccionId;
        progreso.ModuloActualId = await cursoProgresoRepository.ObtenerModuloIdPorLeccionAsync(dto.LeccionId);

        var totalLecciones = await cursoProgresoRepository.ObtenerTotalLeccionesAsync(dto.CursoId);
        var completadas = await cursoProgresoRepository.ContarLeccionesCompletadasAsync(dto.CursoId, usuarioId);
        progreso.PorcentajeCompletado = totalLecciones == 0
            ? 0
            : (int)Math.Round(completadas * 100.0 / totalLecciones);

        cursoProgresoRepository.Update(progreso);
        await cursoProgresoRepository.SaveAsync();
    }

    public async Task<CursoFinalizacionResultDto> FinalizarCursoAsync(CursoFinalizacionDto dto, int usuarioId)
    {
        var progreso = await cursoProgresoRepository.ObtenerProgresoAsync(dto.CursoId, usuarioId)
            ?? throw new BusinessRuleException("No está inscrito en este curso.");

        if (progreso.Estado == "Completado")
            throw new BusinessRuleException("Este curso ya fue completado.");

        var totalLecciones = await cursoProgresoRepository.ObtenerTotalLeccionesAsync(dto.CursoId);
        var leccionesCompletadas = await cursoProgresoRepository.ContarLeccionesCompletadasAsync(
            dto.CursoId, usuarioId);

        if (totalLecciones > 0 && leccionesCompletadas < totalLecciones)
            throw new BusinessRuleException("Debes completar todas las lecciones antes de finalizar el curso.");

        var calificacion = dto.CalificacionFinal.GetValueOrDefault();

        if (calificacion < CursoRules.CalificacionMinimaCompletar)
            throw new BusinessRuleException(
                $"Necesitas al menos {CursoRules.CalificacionMinimaCompletar}% de aciertos para completar el curso. Tu calificación actual es {calificacion}%.");
        progreso.Estado = "Completado";
        progreso.FechaFinalizacion = DateTime.UtcNow;
        progreso.CalificacionFinal = calificacion;
        progreso.PorcentajeCompletado = 100;

        cursoProgresoRepository.Update(progreso);

        InsigniaUsuarioDto? insigniaObtenida = null;
        var totalPreguntas = await cursoProgresoRepository.ObtenerTotalPreguntasAsync(dto.CursoId);
        var calificacionPerfecta = calificacion >= 100;
        var insigniaNueva = false;

        if (calificacionPerfecta && totalPreguntas > 0)
        {
            var yaTieneInsignia = await cursoProgresoRepository.ExisteInsigniaAsync(
                usuarioId,
                dto.CursoId,
                UsuarioInsigniaCurso.TipoPuntuacionPerfecta);

            if (!yaTieneInsignia)
            {
                await cursoProgresoRepository.RegistrarInsigniaAsync(new UsuarioInsigniaCurso
                {
                    UsuarioId = usuarioId,
                    CursoId = dto.CursoId,
                    Tipo = UsuarioInsigniaCurso.TipoPuntuacionPerfecta,
                    FechaObtencida = DateTime.UtcNow
                });
                insigniaNueva = true;
            }
        }

        await cursoProgresoRepository.SaveAsync();

        if (insigniaNueva)
        {
            var curso = await cursoProgresoRepository.ObtenerCursoResumenAsync(dto.CursoId);
            if (curso is not null)
            {
                var insignias = await cursoProgresoRepository.ObtenerInsigniasUsuarioAsync(usuarioId);
                var insignia = insignias.FirstOrDefault(i =>
                    i.CursoId == dto.CursoId &&
                    i.Tipo == UsuarioInsigniaCurso.TipoPuntuacionPerfecta);

                if (insignia is not null)
                {
                    insigniaObtenida = MapearInsignia(insignia, curso.Titulo);
                }
            }
        }

        return new CursoFinalizacionResultDto
        {
            CalificacionFinal = calificacion,
            InsigniaObtenida = insigniaObtenida is not null,
            Insignia = insigniaObtenida
        };
    }

    public async Task<PerfilLogrosDto> ObtenerLogrosPerfilAsync(int usuarioId)
    {
        var completados = await cursoProgresoRepository.ObtenerCursosCompletadosAsync(usuarioId);
        var insignias = await cursoProgresoRepository.ObtenerInsigniasUsuarioAsync(usuarioId);
        var cursosConInsignia = insignias
            .Where(i => i.Tipo == UsuarioInsigniaCurso.TipoPuntuacionPerfecta)
            .Select(i => i.CursoId)
            .ToHashSet();

        var preview = completados.Take(3).ToList();

        return new PerfilLogrosDto
        {
            TotalCursosCompletados = completados.Count,
            TotalInsignias = insignias.Count,
            CursosCompletados = preview.Select(p => new CursoLogroPerfilDto
            {
                CursoId = p.CursoId,
                Titulo = p.Curso.Titulo,
                CalificacionFinal = p.CalificacionFinal ?? 0,
                FechaFinalizacion = p.FechaFinalizacion,
                TieneInsigniaPerfecta = cursosConInsignia.Contains(p.CursoId)
            }).ToList(),
            Insignias = insignias
                .Select(i => MapearInsignia(i, i.Curso.Titulo))
                .ToList()
        };
    }

    public async Task<CursosCompletadosPaginadosDto> ObtenerCursosCompletadosPaginadosAsync(
        int usuarioId, int pagina, int tamanoPagina)
    {
        pagina = Math.Max(1, pagina);
        tamanoPagina = Math.Clamp(tamanoPagina, 1, 50);

        var (items, total) = await cursoProgresoRepository.ObtenerCursosCompletadosPaginadosAsync(
            usuarioId, pagina, tamanoPagina);

        var insignias = await cursoProgresoRepository.ObtenerInsigniasUsuarioAsync(usuarioId);
        var cursosConInsignia = insignias
            .Where(i => i.Tipo == UsuarioInsigniaCurso.TipoPuntuacionPerfecta)
            .Select(i => i.CursoId)
            .ToHashSet();

        return new CursosCompletadosPaginadosDto
        {
            Items = items.Select(p => new CursoLogroPerfilDto
            {
                CursoId = p.CursoId,
                Titulo = p.Curso.Titulo,
                CalificacionFinal = p.CalificacionFinal ?? 0,
                FechaFinalizacion = p.FechaFinalizacion,
                TieneInsigniaPerfecta = cursosConInsignia.Contains(p.CursoId)
            }).ToList(),
            Total = total,
            Pagina = pagina,
            TamanoPagina = tamanoPagina,
            TotalPaginas = (int)Math.Ceiling(total / (double)tamanoPagina)
        };
    }

    public async Task<byte[]> GenerarCertificadoPdfAsync(int cursoId, int usuarioId)
    {
        var progreso = await cursoProgresoRepository.ObtenerProgresoAsync(cursoId, usuarioId)
            ?? throw new BusinessRuleException("No está inscrito en este curso.");

        if (progreso.Estado != "Completado")
            throw new BusinessRuleException("Solo puedes descargar el certificado de cursos completados.");

        var curso = await cursoProgresoRepository.ObtenerCursoResumenAsync(cursoId)
            ?? throw new NotFoundException("curso");

        var nombreUsuario = await cursoProgresoRepository.ObtenerNombreUsuarioAsync(usuarioId)
            ?? "Participante";

        return CertificadoPdfBuilder.Generar(
            nombreUsuario,
            curso.Titulo,
            progreso.CalificacionFinal ?? 0,
            progreso.FechaFinalizacion);
    }

    private static InsigniaUsuarioDto MapearInsignia(UsuarioInsigniaCurso insignia, string cursoTitulo) =>
        new()
        {
            Id = insignia.Id,
            CursoId = insignia.CursoId,
            CursoTitulo = cursoTitulo,
            Tipo = insignia.Tipo,
            Titulo = "Excelencia total",
            Descripcion = $"Obtuviste 100/100 en el curso \"{cursoTitulo}\".",
            FechaObtencida = insignia.FechaObtencida
        };

    public async Task<int> ObtenerPorcentajeProgresoAsync(int cursoId, int usuarioId) =>
        (await cursoProgresoRepository.ObtenerProgresoAsync(cursoId, usuarioId))?.PorcentajeCompletado ?? 0;

    public async Task<CursoProgresoEstadoDto?> ObtenerProgresoDetalladoAsync(int cursoId, int usuarioId)
    {
        var progreso = await cursoProgresoRepository.ObtenerProgresoAsync(cursoId, usuarioId);
        if (progreso is null)
            return null;

        return new CursoProgresoEstadoDto
        {
            PorcentajeCompletado = progreso.PorcentajeCompletado,
            Estado = progreso.Estado,
            LeccionActualId = progreso.LeccionActualId,
            LeccionesCompletadasIds = await cursoProgresoRepository
                .ObtenerIdsLeccionesCompletadasAsync(cursoId, usuarioId)
        };
    }

    public async Task<CursoUsuarioDetalleDto?> ObtenerCursoParaUsuarioAsync(int cursoId, int usuarioId)
    {
        var curso = await cursoProgresoRepository.ObtenerCursoCompletoParaUsuarioAsync(cursoId, usuarioId);
        if (curso is null)
            return null;

        var progresoUsuario = await cursoProgresoRepository.ObtenerProgresoAsync(cursoId, usuarioId);
        var leccionesCompletadas = await cursoProgresoRepository.ObtenerIdsLeccionesCompletadasAsync(cursoId, usuarioId);

        return new CursoUsuarioDetalleDto
        {
            Id = curso.Id,
            Titulo = curso.Titulo,
            DescripcionLarga = curso.DescripcionLarga,
            VideoIntroUrl = curso.VideoIntroUrl,
            ImagenBase64 = curso.ImagenDestacada is { Length: > 0 }
                ? $"data:image/png;base64,{Convert.ToBase64String(curso.ImagenDestacada)}"
                : null,
            Progreso = progresoUsuario is null
                ? null
                : new CursoProgresoEstadoDto
                {
                    PorcentajeCompletado = progresoUsuario.PorcentajeCompletado,
                    Estado = progresoUsuario.Estado,
                    LeccionActualId = progresoUsuario.LeccionActualId,
                    LeccionesCompletadasIds = leccionesCompletadas
                },
            Modulos = curso.Modulos
                .OrderBy(m => m.Orden)
                .Select(m => new ModuloUsuarioDto
                {
                    Id = m.Id,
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
